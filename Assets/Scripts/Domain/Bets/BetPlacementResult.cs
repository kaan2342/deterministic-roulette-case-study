public readonly struct BetPlacementResult
{
    private BetPlacementResult(
        bool success,
        BetPlacementFailureReason failureReason,
        string betId,
        int placedChipValue,
        int stakeOnBet,
        int currentBankroll,
        string message)
    {
        Success = success;
        FailureReason = failureReason;
        BetId = betId;
        PlacedChipValue = placedChipValue;
        StakeOnBet = stakeOnBet;
        CurrentBankroll = currentBankroll;
        Message = message;
    }

    public bool Success { get; }

    public BetPlacementFailureReason FailureReason { get; }

    public string BetId { get; }

    public int PlacedChipValue { get; }

    public int StakeOnBet { get; }

    public int CurrentBankroll { get; }

    public string Message { get; }

    public static BetPlacementResult CreateSuccess(string betId, int placedChipValue, int stakeOnBet, int currentBankroll)
    {
        return new BetPlacementResult(true, BetPlacementFailureReason.None, betId, placedChipValue, stakeOnBet, currentBankroll, string.Empty);
    }

    public static BetPlacementResult CreateFailure(
        BetPlacementFailureReason failureReason,
        string betId,
        int placedChipValue,
        int currentBankroll,
        string message)
    {
        return new BetPlacementResult(false, failureReason, betId, placedChipValue, 0, currentBankroll, message);
    }
}
