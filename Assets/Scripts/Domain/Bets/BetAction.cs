public readonly struct BetAction
{
    public BetAction(string betId, int chipValue)
    {
        BetId = betId;
        ChipValue = chipValue;
    }

    public string BetId { get; }

    public int ChipValue { get; }
}
