using System.Globalization;

public static class RouletteFormatUtility
{
    public static string FormatVariant(RouletteVariant variant)
    {
        return variant == RouletteVariant.American ? "American (0 / 00)" : "European (0)";
    }

    public static string FormatPhase(GamePhase phase)
    {
        return phase switch
        {
            GamePhase.BettingOpen => "Betting Open",
            GamePhase.Spinning => "Spinning",
            GamePhase.Resolving => "Resolving",
            GamePhase.RoundComplete => "Round Complete",
            _ => "Uninitialized",
        };
    }

    public static string FormatBetKind(BetKind kind)
    {
        return kind switch
        {
            BetKind.RedBlack => "Red / Black",
            BetKind.EvenOdd => "Even / Odd",
            BetKind.HighLow => "High / Low",
            BetKind.SixLine => "Six Line",
            _ => kind.ToString(),
        };
    }

    public static string FormatBetButton(BetDefinition definition)
    {
        return $"{definition.DisplayName} ({definition.PayoutOdds}:1)";
    }

    public static string FormatActiveBet(ActiveBet activeBet)
    {
        return $"{activeBet.Definition.DisplayName} | Stake {FormatChips(activeBet.TotalStake)}";
    }

    public static string FormatSettlement(BetSettlement settlement)
    {
        if (settlement.IsWinningBet)
        {
            return
                $"{settlement.DisplayName} | Stake {FormatChips(settlement.Stake)} | Return {FormatChips(settlement.TotalReturn)} | Profit {FormatSignedProfit(settlement.Profit)}";
        }

        return $"{settlement.DisplayName} | Stake {FormatChips(settlement.Stake)} | Lost {FormatChips(settlement.Stake)}";
    }

    public static string FormatRoundHeadline(RoundResult roundResult)
    {
        var sourceLabel = roundResult.SpinResult.WasForced ? "Forced" : "Random";
        return
            $"Winning pocket {roundResult.SpinResult.WinningPocket} ({roundResult.SpinResult.WinningColor}) | {sourceLabel} | Net {FormatSignedProfit(roundResult.NetChange)}";
    }

    public static string FormatHistoryEntry(RoundHistoryEntry historyEntry)
    {
        var sourceLabel = historyEntry.WasForced ? "Forced" : "Random";
        return
            $"#{historyEntry.SpinIndex} | {historyEntry.WinningPocketLabel} ({historyEntry.WinningColor}) | {sourceLabel} | Net {FormatSignedProfit(historyEntry.NetChange)} | {FormatChips(historyEntry.BalanceBeforeRound)} -> {FormatChips(historyEntry.BalanceAfterRound)}";
    }

    public static string FormatChips(int amount)
    {
        return amount.ToString(CultureInfo.InvariantCulture);
    }

    public static string FormatSignedProfit(int amount)
    {
        return FormatSignedAmount(amount);
    }

    public static string FormatSignedAmount(int amount)
    {
        return amount > 0
            ? $"+{amount.ToString(CultureInfo.InvariantCulture)}"
            : amount.ToString(CultureInfo.InvariantCulture);
    }
}
