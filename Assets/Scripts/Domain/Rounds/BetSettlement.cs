public readonly struct BetSettlement
{
    public BetSettlement(
        string betId,
        string displayName,
        BetKind kind,
        int stake,
        int payoutOdds,
        bool isWinningBet,
        int profit,
        int totalReturn)
    {
        BetId = betId;
        DisplayName = displayName;
        Kind = kind;
        Stake = stake;
        PayoutOdds = payoutOdds;
        IsWinningBet = isWinningBet;
        Profit = profit;
        TotalReturn = totalReturn;
    }

    public string BetId { get; }
    public string DisplayName { get; }
    public BetKind Kind { get; }
    public int Stake { get; }
    public int PayoutOdds { get; }
    public bool IsWinningBet { get; }
    public int Profit { get; }
    public int TotalReturn { get; }
}
