using System.Collections.Generic;

public sealed class RoundState
{
    private readonly List<ActiveBet> _activeBets = new();
    private readonly List<BetAction> _betActions = new();

    public RoundState(int balanceAtRoundStart)
    {
        Phase = GamePhase.Uninitialized;
        BalanceAtRoundStart = balanceAtRoundStart;
    }

    public GamePhase Phase { get; set; }
    public int BalanceAtRoundStart { get; private set; }
    public RouletteNumber? PendingForcedPocket { get; private set; }
    public RouletteNumber? LastResolvedPocket { get; private set; }
    public bool LastResolutionUsedForcedPocket { get; private set; }
    public RoundResult LastRoundResult { get; private set; }
    public IReadOnlyList<ActiveBet> ActiveBets => _activeBets;
    public IReadOnlyList<BetAction> BetActions => _betActions;

    public int TotalStakeOnTable
    {
        get
        {
            var totalStake = 0;
            for (var index = 0; index < _activeBets.Count; index++)
            {
                totalStake += _activeBets[index].TotalStake;
            }

            return totalStake;
        }
    }

    public void SetPendingForcedPocket(RouletteNumber pocket)
    {
        PendingForcedPocket = pocket;
    }

    public void ClearPendingForcedPocket()
    {
        PendingForcedPocket = null;
    }

    public ActiveBet FindActiveBet(string betId)
    {
        for (var index = 0; index < _activeBets.Count; index++)
        {
            if (_activeBets[index].Definition.Id == betId)
            {
                return _activeBets[index];
            }
        }

        return null;
    }

    public ActiveBet AddActiveBet(BetDefinition definition, int initialStake)
    {
        var activeBet = new ActiveBet(definition, initialStake);
        _activeBets.Add(activeBet);
        return activeBet;
    }

    public void RecordBetAction(string betId, int chipValue)
    {
        _betActions.Add(new BetAction(betId, chipValue));
    }

    public bool TryUndoLatestBetAction(out int refundedAmount)
    {
        refundedAmount = 0;

        if (_betActions.Count == 0)
        {
            return false;
        }

        var latestActionIndex = _betActions.Count - 1;
        var latestAction = _betActions[latestActionIndex];
        var activeBet = FindActiveBet(latestAction.BetId);
        if (activeBet == null)
        {
            _betActions.RemoveAt(latestActionIndex);
            return false;
        }

        activeBet.RemoveStake(latestAction.ChipValue);
        if (activeBet.TotalStake == 0)
        {
            _activeBets.Remove(activeBet);
        }

        _betActions.RemoveAt(latestActionIndex);
        refundedAmount = latestAction.ChipValue;
        return true;
    }

    public int RefundAndClearActiveBets()
    {
        var refundedAmount = TotalStakeOnTable;
        _activeBets.Clear();
        _betActions.Clear();
        return refundedAmount;
    }

    public void CompleteRound(RoundResult roundResult)
    {
        LastRoundResult = roundResult;
        RecordResolvedPocket(roundResult.SpinResult.WinningPocket, roundResult.SpinResult.WasForced);
        _activeBets.Clear();
        _betActions.Clear();
        Phase = GamePhase.RoundComplete;
    }

    public void PrepareForNextRound(int balanceAtRoundStart)
    {
        _activeBets.Clear();
        _betActions.Clear();
        PendingForcedPocket = null;
        BalanceAtRoundStart = balanceAtRoundStart;
        Phase = GamePhase.BettingOpen;
    }

    public void ResetForVariantChange(int balanceAtRoundStart)
    {
        _activeBets.Clear();
        _betActions.Clear();
        PendingForcedPocket = null;
        LastResolvedPocket = null;
        LastResolutionUsedForcedPocket = false;
        LastRoundResult = null;
        BalanceAtRoundStart = balanceAtRoundStart;
        Phase = GamePhase.BettingOpen;
    }

    public void RestoreForSessionResume(
        int balanceAtRoundStart,
        RouletteNumber? pendingForcedPocket,
        IReadOnlyList<ActiveBet> activeBets,
        RouletteNumber? lastResolvedPocket,
        bool lastResolutionUsedForcedPocket)
    {
        _activeBets.Clear();
        _betActions.Clear();
        if (activeBets != null)
        {
            for (var index = 0; index < activeBets.Count; index++)
            {
                _activeBets.Add(activeBets[index]);
            }
        }

        BalanceAtRoundStart = balanceAtRoundStart;
        PendingForcedPocket = pendingForcedPocket;
        LastResolvedPocket = lastResolvedPocket;
        LastResolutionUsedForcedPocket = lastResolutionUsedForcedPocket;
        LastRoundResult = null;
        Phase = GamePhase.BettingOpen;
    }

    private void RecordResolvedPocket(RouletteNumber pocket, bool usedForcedPocket)
    {
        LastResolvedPocket = pocket;
        LastResolutionUsedForcedPocket = usedForcedPocket;
    }
}
