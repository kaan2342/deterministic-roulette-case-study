using System;

public static class RoulettePayoutUtility
{
    public static int GetPayoutMultiplier(BetKind betKind)
    {
        return betKind switch
        {
            BetKind.Straight => 35,
            BetKind.Split => 17,
            BetKind.Street => 11,
            BetKind.Corner => 8,
            BetKind.SixLine => 5,
            BetKind.Dozen => 2,
            BetKind.Column => 2,
            BetKind.RedBlack => 1,
            BetKind.EvenOdd => 1,
            BetKind.HighLow => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(betKind), betKind, "Unsupported roulette bet kind."),
        };
    }

    public static BetSettlement CalculateSettlement(ActiveBet activeBet, RouletteNumber winningPocket)
    {
        var definition = activeBet.Definition;
        var stake = activeBet.TotalStake;
        var isWinningBet = definition.CoversPocket(winningPocket);
        var profit = isWinningBet ? CalculateProfit(stake, definition.PayoutOdds) : 0;
        var totalReturn = isWinningBet ? stake + profit : 0;

        return new BetSettlement(
            definition.Id,
            definition.DisplayName,
            definition.Kind,
            stake,
            definition.PayoutOdds,
            isWinningBet,
            profit,
            totalReturn);
    }

    public static int CalculateProfit(int stake, int payoutMultiplier)
    {
        return stake * payoutMultiplier;
    }
}
