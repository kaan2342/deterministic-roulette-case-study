using System.Collections.Generic;

public sealed class BetEvaluator
{
    public RoundResult Evaluate(IReadOnlyList<ActiveBet> activeBets, SpinResult spinResult, int balanceBeforeRound)
    {
        var settlements = new List<BetSettlement>(activeBets.Count);
        var totalStaked = 0;
        var totalReturned = 0;

        for (var index = 0; index < activeBets.Count; index++)
        {
            var activeBet = activeBets[index];
            totalStaked += activeBet.TotalStake;

            var settlement = RoulettePayoutUtility.CalculateSettlement(activeBet, spinResult.WinningPocket);
            settlements.Add(settlement);
            totalReturned += settlement.TotalReturn;
        }

        return new RoundResult(spinResult, settlements, totalStaked, totalReturned, balanceBeforeRound);
    }
}
