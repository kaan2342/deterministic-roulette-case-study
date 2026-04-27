using System;
using System.Collections.Generic;

public sealed class GameSessionState
{
    private readonly List<RouletteNumber> _resolvedPocketHistory = new();
    private readonly List<RoundHistoryEntry> _historyEntries = new();

    public GameSessionState(RouletteVariant variant, int startingBankroll)
    {
        if (startingBankroll < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(startingBankroll), startingBankroll, "Starting bankroll cannot be negative.");
        }

        StartingBankroll = startingBankroll;
        CurrentBankroll = startingBankroll;
        Variant = variant;
        Ruleset = RouletteRuleset.Create(variant);
        CurrentRound = new RoundState(startingBankroll)
        {
            Phase = GamePhase.BettingOpen,
        };
        Statistics = new SessionStatistics();
    }

    public RouletteVariant Variant { get; private set; }
    public RouletteRuleset Ruleset { get; private set; }
    public RoundState CurrentRound { get; }
    public int StartingBankroll { get; }
    public int CurrentBankroll { get; set; }
    public int CompletedSpins => _resolvedPocketHistory.Count;
    public IReadOnlyList<RoundHistoryEntry> HistoryEntries => _historyEntries;

    public SessionStatistics Statistics { get; }

    public void SetVariant(RouletteVariant variant)
    {
        Variant = variant;
        Ruleset = RouletteRuleset.Create(variant);
        CurrentRound.ResetForVariantChange(CurrentBankroll);
    }

    public void ResetForFreshStart(RouletteVariant variant)
    {
        Variant = variant;
        Ruleset = RouletteRuleset.Create(variant);
        CurrentBankroll = StartingBankroll;
        _resolvedPocketHistory.Clear();
        _historyEntries.Clear();
        Statistics.Reset();
        CurrentRound.ResetForVariantChange(CurrentBankroll);
    }

    public void RecordRoundResult(RoundResult roundResult)
    {
        _resolvedPocketHistory.Add(roundResult.SpinResult.WinningPocket);
        _historyEntries.Add(RoundHistoryEntry.FromRoundResult(_historyEntries.Count + 1, roundResult));
        Statistics.RecordRound(roundResult);
        CurrentRound.CompleteRound(roundResult);
    }

    public void RestoreHistoryEntries(IReadOnlyList<RoundHistoryEntry> historyEntries)
    {
        _resolvedPocketHistory.Clear();
        _historyEntries.Clear();

        if (historyEntries != null)
        {
            for (var index = 0; index < historyEntries.Count; index++)
            {
                var historyEntry = historyEntries[index];
                if (historyEntry == null)
                {
                    continue;
                }

                _historyEntries.Add(historyEntry.Clone());
                if (RouletteNumber.TryParse(historyEntry.WinningPocketLabel, out var winningPocket))
                {
                    _resolvedPocketHistory.Add(winningPocket);
                }
            }
        }

        Statistics.Rebuild(_historyEntries);
    }

    public static bool TryCreateFromSaveData(
        RouletteSessionSaveData saveData,
        out GameSessionState sessionState,
        out string message)
    {
        sessionState = null;

        if (saveData == null)
        {
            message = "No saved session data was provided.";
            return false;
        }

        if (saveData.StartingBankroll < 0)
        {
            message = "Saved session contains an invalid starting bankroll.";
            return false;
        }

        if (saveData.CurrentBankroll < 0)
        {
            message = "Saved session contains an invalid current bankroll.";
            return false;
        }

        var restoredSession = new GameSessionState(saveData.Variant, saveData.StartingBankroll)
        {
            CurrentBankroll = saveData.CurrentBankroll,
        };

        var historyEntries = saveData.HistoryEntries ?? Array.Empty<RoundHistoryEntry>();
        restoredSession.RestoreHistoryEntries(historyEntries);

        var restoredActiveBets = new List<ActiveBet>();
        var activeBetSaveData = saveData.ActiveBets ?? Array.Empty<ActiveBetSaveData>();
        for (var index = 0; index < activeBetSaveData.Length; index++)
        {
            var activeBetData = activeBetSaveData[index];
            if (activeBetData == null || string.IsNullOrWhiteSpace(activeBetData.BetId))
            {
                continue;
            }

            if (activeBetData.TotalStake <= 0)
            {
                message = $"Saved session contains an invalid stake for bet '{activeBetData.BetId}'.";
                return false;
            }

            if (!restoredSession.Ruleset.BetCatalog.TryGetDefinition(activeBetData.BetId, out var definition))
            {
                message = $"Saved session references unknown bet id '{activeBetData.BetId}' for {saveData.Variant} roulette.";
                return false;
            }

            restoredActiveBets.Add(new ActiveBet(definition, activeBetData.TotalStake));
        }

        RouletteNumber? pendingForcedPocket = null;
        if (!string.IsNullOrWhiteSpace(saveData.PendingForcedPocketLabel))
        {
            if (!RouletteNumber.TryParse(saveData.PendingForcedPocketLabel, out var parsedPendingPocket))
            {
                message = $"Saved session contains an invalid forced pocket label '{saveData.PendingForcedPocketLabel}'.";
                return false;
            }

            if (!restoredSession.Ruleset.ContainsPocket(parsedPendingPocket))
            {
                message = $"Saved session forced pocket '{saveData.PendingForcedPocketLabel}' is not valid for {saveData.Variant} roulette.";
                return false;
            }

            pendingForcedPocket = parsedPendingPocket;
        }

        RouletteNumber? lastResolvedPocket = null;
        var lastResolutionUsedForcedPocket = false;
        if (historyEntries.Length > 0)
        {
            var lastHistoryEntry = historyEntries[historyEntries.Length - 1];
            if (lastHistoryEntry != null && RouletteNumber.TryParse(lastHistoryEntry.WinningPocketLabel, out var parsedWinningPocket))
            {
                lastResolvedPocket = parsedWinningPocket;
                lastResolutionUsedForcedPocket = lastHistoryEntry.WasForced;
            }
        }

        var minimumExpectedRoundBalance = restoredSession.CurrentBankroll;
        for (var index = 0; index < restoredActiveBets.Count; index++)
        {
            minimumExpectedRoundBalance += restoredActiveBets[index].TotalStake;
        }

        var restoredRoundBalance = saveData.CurrentRoundBalanceAtRoundStart >= minimumExpectedRoundBalance
            ? saveData.CurrentRoundBalanceAtRoundStart
            : minimumExpectedRoundBalance;

        restoredSession.CurrentRound.RestoreForSessionResume(
            restoredRoundBalance,
            pendingForcedPocket,
            restoredActiveBets,
            lastResolvedPocket,
            lastResolutionUsedForcedPocket);

        sessionState = restoredSession;
        message = "Session restored from save data.";
        return true;
    }
}
