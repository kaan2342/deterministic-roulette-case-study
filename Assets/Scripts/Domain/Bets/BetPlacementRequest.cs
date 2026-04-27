public readonly struct BetPlacementRequest
{
    public BetPlacementRequest(string betId, int chipValue)
    {
        BetId = betId;
        ChipValue = chipValue;
    }

    public string BetId { get; }

    public int ChipValue { get; }
}
