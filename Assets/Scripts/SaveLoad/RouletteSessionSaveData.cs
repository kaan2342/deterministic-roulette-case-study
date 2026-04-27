using System;

[Serializable]
public sealed class RouletteSessionSaveData
{
    public string SavedAtUtc;
    public RouletteVariant Variant;
    public int StartingBankroll;
    public int CurrentBankroll;
    public int CurrentRoundBalanceAtRoundStart;
    public string PendingForcedPocketLabel;
    public ActiveBetSaveData[] ActiveBets;
    public RoundHistoryEntry[] HistoryEntries;
}
