using System;
using System.Collections.Generic;

public sealed class RoundResult
{
    private readonly BetSettlement[] _settlements;

    public RoundResult(
        SpinResult spinResult,
        IReadOnlyList<BetSettlement> settlements,
        int totalStaked,
        int totalReturned,
        int balanceBeforeRound)
    {
        if (settlements == null)
        {
            throw new ArgumentNullException(nameof(settlements));
        }

        SpinResult = spinResult;
        _settlements = new BetSettlement[settlements.Count];
        for (var index = 0; index < settlements.Count; index++)
        {
            _settlements[index] = settlements[index];
        }

        TotalStaked = totalStaked;
        TotalReturned = totalReturned;
        BalanceBeforeRound = balanceBeforeRound;
        BalanceAfterRound = balanceBeforeRound - totalStaked + totalReturned;
    }

    public SpinResult SpinResult { get; }

    public IReadOnlyList<BetSettlement> Settlements => _settlements;

    public int TotalStaked { get; }
    public int TotalReturned { get; }
    public int BalanceBeforeRound { get; }
    public int BalanceAfterRound { get; }
    public int NetChange => TotalReturned - TotalStaked;
}
