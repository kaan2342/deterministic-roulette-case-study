using System;

public sealed class RouletteGameController
{
    private readonly BetManager _betManager;
    private readonly BetEvaluator _betEvaluator;
    private readonly Random _random;

    public RouletteGameController(RouletteVariant variant, int startingBankroll, int? randomSeed = null)
        : this(new GameSessionState(variant, startingBankroll), randomSeed)
    {
    }

    private RouletteGameController(GameSessionState sessionState, int? randomSeed = null)
    {
        SessionState = sessionState ?? throw new ArgumentNullException(nameof(sessionState));
        _betManager = new BetManager();
        _betEvaluator = new BetEvaluator();
        _random = randomSeed.HasValue ? new Random(randomSeed.Value) : new Random();
    }

    public GameSessionState SessionState { get; }

    public event Action<RouletteNumber, bool> WinningPocketResolved;
    public event Action<RoundResult> RoundResolved;
    public event Action BettingStateChanged;

    public static bool TryCreateFromSaveData(
        RouletteSessionSaveData saveData,
        int? randomSeed,
        out RouletteGameController controller,
        out string message)
    {
        controller = null;
        if (!GameSessionState.TryCreateFromSaveData(saveData, out var sessionState, out message))
        {
            return false;
        }

        controller = new RouletteGameController(sessionState, randomSeed);
        message = "Roulette game controller restored from saved session.";
        return true;
    }

    public void SetVariant(RouletteVariant variant)
    {
        _betManager.RefundAndClearAll(SessionState);
        SessionState.SetVariant(variant);
        BettingStateChanged?.Invoke();
    }

    public void ResetForFreshStart(RouletteVariant variant)
    {
        SessionState.ResetForFreshStart(variant);
        BettingStateChanged?.Invoke();
    }

    public BetPlacementResult TryPlaceBet(string betId, int chipValue)
    {
        var result = _betManager.TryPlaceBet(SessionState, new BetPlacementRequest(betId, chipValue));
        if (result.Success)
        {
            BettingStateChanged?.Invoke();
        }

        return result;
    }

    public int RefundAndClearAllBets()
    {
        var refundedAmount = _betManager.RefundAndClearAll(SessionState);
        BettingStateChanged?.Invoke();
        return refundedAmount;
    }

    public bool TryUndoLatestBet()
    {
        var success = _betManager.TryUndoLatestBet(SessionState);
        if (success)
        {
            BettingStateChanged?.Invoke();
        }

        return success;
    }

    public bool TryDoubleActiveBets()
    {
        var doubledAmount = 0;
        if (SessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            return false;
        }

        var activeBets = SessionState.CurrentRound.ActiveBets;
        if (activeBets.Count == 0)
        {
            return false;
        }

        var betIds = new string[activeBets.Count];
        var stakes = new int[activeBets.Count];
        for (var index = 0; index < activeBets.Count; index++)
        {
            betIds[index] = activeBets[index].Definition.Id;
            stakes[index] = activeBets[index].TotalStake;
            doubledAmount += stakes[index];
        }

        if (SessionState.CurrentBankroll < doubledAmount)
        {
            return false;
        }

        for (var index = 0; index < betIds.Length; index++)
        {
            var placementResult = _betManager.TryPlaceBet(SessionState, new BetPlacementRequest(betIds[index], stakes[index]));
            if (!placementResult.Success)
            {
                BettingStateChanged?.Invoke();
                return false;
            }
        }

        BettingStateChanged?.Invoke();
        return true;
    }

    public bool TryRepeatPreviousBets()
    {
        int repeatedAmount = 0;
        if (SessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            return false;
        }

        var lastRoundResult = SessionState.CurrentRound.LastRoundResult;
        if (lastRoundResult == null || lastRoundResult.Settlements.Count == 0)
        {
            return false;
        }

        var betIds = new string[lastRoundResult.Settlements.Count];
        var stakes = new int[lastRoundResult.Settlements.Count];
        for (var index = 0; index < lastRoundResult.Settlements.Count; index++)
        {
            var settlement = lastRoundResult.Settlements[index];
            betIds[index] = settlement.BetId;
            stakes[index] = settlement.Stake;
            repeatedAmount += settlement.Stake;
        }

        if (SessionState.CurrentBankroll < repeatedAmount)
        {
            return false;
        }

        for (var index = 0; index < betIds.Length; index++)
        {
            var placementResult = _betManager.TryPlaceBet(SessionState, new BetPlacementRequest(betIds[index], stakes[index]));
            if (!placementResult.Success)
            {
                BettingStateChanged?.Invoke();
                return false;
            }
        }

        BettingStateChanged?.Invoke();
        return true;
    }

    public bool CanUndoLatestBet()
    {
        return SessionState.CurrentRound.Phase == GamePhase.BettingOpen
            && SessionState.CurrentRound.BetActions.Count > 0;
    }

    public bool CanDoubleActiveBets()
    {
        var totalStake = SessionState.CurrentRound.TotalStakeOnTable;
        return SessionState.CurrentRound.Phase == GamePhase.BettingOpen
            && totalStake > 0
            && SessionState.CurrentBankroll >= totalStake;
    }

    public bool CanRepeatPreviousBets()
    {
        var lastRoundResult = SessionState.CurrentRound.LastRoundResult;
        if (SessionState.CurrentRound.Phase != GamePhase.BettingOpen
            || lastRoundResult == null
            || lastRoundResult.Settlements.Count == 0)
        {
            return false;
        }

        var totalStake = 0;
        for (var index = 0; index < lastRoundResult.Settlements.Count; index++)
        {
            totalStake += lastRoundResult.Settlements[index].Stake;
        }

        return SessionState.CurrentBankroll >= totalStake;
    }

    public void QueueForcedPocket(RouletteNumber pocket)
    {
        if (!SessionState.Ruleset.ContainsPocket(pocket))
        {
            throw new InvalidOperationException($"Pocket '{pocket}' is not valid for {SessionState.Variant} roulette.");
        }

        SessionState.CurrentRound.SetPendingForcedPocket(pocket);
    }

    public void ClearForcedPocket()
    {
        SessionState.CurrentRound.ClearPendingForcedPocket();
    }

    public void OpenBettingForNextRound()
    {
        SessionState.CurrentRound.PrepareForNextRound(SessionState.CurrentBankroll);
        BettingStateChanged?.Invoke();
    }

    public RouletteNumber ResolveNextWinningPocket()
    {
        return ResolveRound().SpinResult.WinningPocket;
    }

    public RoundResult ResolveRound()
    {
        if (SessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            throw new InvalidOperationException(
                $"Cannot resolve a spin while the game phase is '{SessionState.CurrentRound.Phase}'.");
        }

        SessionState.CurrentRound.Phase = GamePhase.Spinning;

        var usedForcedPocket = SessionState.CurrentRound.PendingForcedPocket.HasValue;
        RouletteNumber winningPocket;

        if (usedForcedPocket)
        {
            winningPocket = SessionState.CurrentRound.PendingForcedPocket.Value;
            SessionState.CurrentRound.ClearPendingForcedPocket();
        }
        else
        {
            var wheelOrder = SessionState.Ruleset.WheelOrder;
            winningPocket = wheelOrder[_random.Next(wheelOrder.Count)];
        }

        var spinResult = new SpinResult(
            SessionState.Variant,
            winningPocket,
            SessionState.Ruleset.GetPocketColor(winningPocket),
            usedForcedPocket,
            SessionState.Ruleset.GetWheelIndex(winningPocket));

        SessionState.CurrentRound.Phase = GamePhase.Resolving;
        var roundResult = _betEvaluator.Evaluate(
            SessionState.CurrentRound.ActiveBets,
            spinResult,
            SessionState.CurrentRound.BalanceAtRoundStart);

        SessionState.CurrentBankroll = roundResult.BalanceAfterRound;
        SessionState.RecordRoundResult(roundResult);

        WinningPocketResolved?.Invoke(winningPocket, usedForcedPocket);
        RoundResolved?.Invoke(roundResult);
        return roundResult;
    }

    public RouletteSessionSaveData CreateSaveData()
    {
        var activeBets = SessionState.CurrentRound.ActiveBets;
        var activeBetData = new ActiveBetSaveData[activeBets.Count];
        for (var index = 0; index < activeBets.Count; index++)
        {
            activeBetData[index] = ActiveBetSaveData.FromActiveBet(activeBets[index]);
        }

        var historyEntries = SessionState.HistoryEntries;
        var historyData = new RoundHistoryEntry[historyEntries.Count];
        for (var index = 0; index < historyEntries.Count; index++)
        {
            historyData[index] = historyEntries[index].Clone();
        }

        var resumeRoundBalanceAtStart = ResolveResumeRoundBalanceAtStart();

        return new RouletteSessionSaveData
        {
            SavedAtUtc = DateTime.UtcNow.ToString("O"),
            Variant = SessionState.Variant,
            StartingBankroll = SessionState.StartingBankroll,
            CurrentBankroll = SessionState.CurrentBankroll,
            CurrentRoundBalanceAtRoundStart = resumeRoundBalanceAtStart,
            PendingForcedPocketLabel = SessionState.CurrentRound.PendingForcedPocket?.Label,
            ActiveBets = activeBetData,
            HistoryEntries = historyData,
        };
    }

    private int ResolveResumeRoundBalanceAtStart()
    {
        var minimumResumeBalance = SessionState.CurrentBankroll + SessionState.CurrentRound.TotalStakeOnTable;
        if (SessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            return minimumResumeBalance;
        }

        return SessionState.CurrentRound.BalanceAtRoundStart >= minimumResumeBalance
            ? SessionState.CurrentRound.BalanceAtRoundStart
            : minimumResumeBalance;
    }
}
