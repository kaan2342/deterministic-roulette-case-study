using System;

[Serializable]
public sealed class RoundHistoryEntry
{
    public int SpinIndex;
    public RouletteVariant Variant;
    public string WinningPocketLabel;
    public RouletteColor WinningColor;
    public bool WasForced;
    public int WheelIndex;
    public int TotalStaked;
    public int TotalReturned;
    public int NetChange;
    public int BalanceBeforeRound;
    public int BalanceAfterRound;

    public static RoundHistoryEntry FromRoundResult(int spinIndex, RoundResult roundResult)
    {
        return new RoundHistoryEntry
        {
            SpinIndex = spinIndex,
            Variant = roundResult.SpinResult.Variant,
            WinningPocketLabel = roundResult.SpinResult.WinningPocket.Label,
            WinningColor = roundResult.SpinResult.WinningColor,
            WasForced = roundResult.SpinResult.WasForced,
            WheelIndex = roundResult.SpinResult.WheelIndex,
            TotalStaked = roundResult.TotalStaked,
            TotalReturned = roundResult.TotalReturned,
            NetChange = roundResult.NetChange,
            BalanceBeforeRound = roundResult.BalanceBeforeRound,
            BalanceAfterRound = roundResult.BalanceAfterRound,
        };
    }

    public RoundHistoryEntry Clone()
    {
        return new RoundHistoryEntry
        {
            SpinIndex = SpinIndex,
            Variant = Variant,
            WinningPocketLabel = WinningPocketLabel,
            WinningColor = WinningColor,
            WasForced = WasForced,
            WheelIndex = WheelIndex,
            TotalStaked = TotalStaked,
            TotalReturned = TotalReturned,
            NetChange = NetChange,
            BalanceBeforeRound = BalanceBeforeRound,
            BalanceAfterRound = BalanceAfterRound,
        };
    }
}
