public readonly struct SpinResult
{
    public SpinResult(RouletteVariant variant, RouletteNumber winningPocket, RouletteColor winningColor, bool wasForced, int wheelIndex)
    {
        Variant = variant;
        WinningPocket = winningPocket;
        WinningColor = winningColor;
        WasForced = wasForced;
        WheelIndex = wheelIndex;
    }

    public RouletteVariant Variant { get; }

    public RouletteNumber WinningPocket { get; }

    public RouletteColor WinningColor { get; }

    public bool WasForced { get; }

    public int WheelIndex { get; }
}
