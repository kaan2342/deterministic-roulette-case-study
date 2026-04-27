using System;
using System.Collections.Generic;

public sealed class RouletteRuleset
{
    private readonly Dictionary<RouletteNumber, int> _wheelIndexByPocket;
    private readonly Dictionary<RouletteNumber, RouletteColor> _colorByPocket;

    private RouletteRuleset(
        RouletteVariant variant,
        RouletteNumber[] playablePockets,
        RouletteNumber[] wheelOrder,
        RouletteBetCatalog betCatalog,
        Dictionary<RouletteNumber, RouletteColor> colorByPocket,
        Dictionary<RouletteNumber, int> wheelIndexByPocket)
    {
        Variant = variant;
        PlayablePockets = playablePockets;
        WheelOrder = wheelOrder;
        BetCatalog = betCatalog;
        _colorByPocket = colorByPocket;
        _wheelIndexByPocket = wheelIndexByPocket;
    }

    public RouletteVariant Variant { get; }
    public IReadOnlyList<RouletteNumber> PlayablePockets { get; }
    public IReadOnlyList<RouletteNumber> WheelOrder { get; }
    public RouletteBetCatalog BetCatalog { get; }
    public int PocketCount => PlayablePockets.Count;

    public static RouletteRuleset Create(RouletteVariant variant)
    {
        var playablePockets = CreatePlayablePockets(variant);
        var wheelOrder = CreateWheelOrder(variant);
        ValidateWheelOrder(playablePockets, wheelOrder, variant);

        var colorByPocket = new Dictionary<RouletteNumber, RouletteColor>(playablePockets.Length);
        var wheelIndexByPocket = new Dictionary<RouletteNumber, int>(wheelOrder.Length);

        foreach (var pocket in playablePockets)
        {
            colorByPocket[pocket] = RouletteNumberUtility.GetColor(pocket);
        }

        for (var index = 0; index < wheelOrder.Length; index++)
        {
            wheelIndexByPocket[wheelOrder[index]] = index;
        }

        var betCatalog = RouletteBetCatalogBuilder.Build(variant);
        return new RouletteRuleset(variant, playablePockets, wheelOrder, betCatalog, colorByPocket, wheelIndexByPocket);
    }

    public bool ContainsPocket(RouletteNumber pocket)
    {
        return _colorByPocket.ContainsKey(pocket);
    }

    public RouletteColor GetPocketColor(RouletteNumber pocket)
    {
        if (!_colorByPocket.TryGetValue(pocket, out var color))
        {
            throw new KeyNotFoundException($"Pocket '{pocket}' is not valid for {Variant} roulette.");
        }

        return color;
    }

    public int GetWheelIndex(RouletteNumber pocket)
    {
        if (!_wheelIndexByPocket.TryGetValue(pocket, out var index))
        {
            throw new KeyNotFoundException($"Pocket '{pocket}' is not present in the wheel order for {Variant} roulette.");
        }

        return index;
    }

    private static RouletteNumber[] CreatePlayablePockets(RouletteVariant variant)
    {
        var pocketCount = variant == RouletteVariant.American ? 38 : 37;
        var pockets = new RouletteNumber[pocketCount];
        pockets[0] = RouletteNumber.Zero;

        for (var number = 1; number <= 36; number++)
        {
            pockets[number] = RouletteNumber.Create(number);
        }

        if (variant == RouletteVariant.American)
        {
            pockets[37] = RouletteNumber.DoubleZero;
        }

        return pockets;
    }

    private static RouletteNumber[] CreateWheelOrder(RouletteVariant variant)
    {
        return variant == RouletteVariant.American
            ? new[]
            {
                RouletteNumber.Zero,
                RouletteNumber.Create(28),
                RouletteNumber.Create(9),
                RouletteNumber.Create(26),
                RouletteNumber.Create(30),
                RouletteNumber.Create(11),
                RouletteNumber.Create(7),
                RouletteNumber.Create(20),
                RouletteNumber.Create(32),
                RouletteNumber.Create(17),
                RouletteNumber.Create(5),
                RouletteNumber.Create(22),
                RouletteNumber.Create(34),
                RouletteNumber.Create(15),
                RouletteNumber.Create(3),
                RouletteNumber.Create(24),
                RouletteNumber.Create(36),
                RouletteNumber.Create(13),
                RouletteNumber.Create(1),
                RouletteNumber.DoubleZero,
                RouletteNumber.Create(27),
                RouletteNumber.Create(10),
                RouletteNumber.Create(25),
                RouletteNumber.Create(29),
                RouletteNumber.Create(12),
                RouletteNumber.Create(8),
                RouletteNumber.Create(19),
                RouletteNumber.Create(31),
                RouletteNumber.Create(18),
                RouletteNumber.Create(6),
                RouletteNumber.Create(21),
                RouletteNumber.Create(33),
                RouletteNumber.Create(16),
                RouletteNumber.Create(4),
                RouletteNumber.Create(23),
                RouletteNumber.Create(35),
                RouletteNumber.Create(14),
                RouletteNumber.Create(2),
            }
            : new[]
            {
                RouletteNumber.Zero,
                RouletteNumber.Create(32),
                RouletteNumber.Create(15),
                RouletteNumber.Create(19),
                RouletteNumber.Create(4),
                RouletteNumber.Create(21),
                RouletteNumber.Create(2),
                RouletteNumber.Create(25),
                RouletteNumber.Create(17),
                RouletteNumber.Create(34),
                RouletteNumber.Create(6),
                RouletteNumber.Create(27),
                RouletteNumber.Create(13),
                RouletteNumber.Create(36),
                RouletteNumber.Create(11),
                RouletteNumber.Create(30),
                RouletteNumber.Create(8),
                RouletteNumber.Create(23),
                RouletteNumber.Create(10),
                RouletteNumber.Create(5),
                RouletteNumber.Create(24),
                RouletteNumber.Create(16),
                RouletteNumber.Create(33),
                RouletteNumber.Create(1),
                RouletteNumber.Create(20),
                RouletteNumber.Create(14),
                RouletteNumber.Create(31),
                RouletteNumber.Create(9),
                RouletteNumber.Create(22),
                RouletteNumber.Create(18),
                RouletteNumber.Create(29),
                RouletteNumber.Create(7),
                RouletteNumber.Create(28),
                RouletteNumber.Create(12),
                RouletteNumber.Create(35),
                RouletteNumber.Create(3),
                RouletteNumber.Create(26),
            };
    }

    private static void ValidateWheelOrder(
        IReadOnlyList<RouletteNumber> playablePockets,
        IReadOnlyList<RouletteNumber> wheelOrder,
        RouletteVariant variant)
    {
        if (playablePockets.Count != wheelOrder.Count)
        {
            throw new InvalidOperationException(
                $"The wheel order count ({wheelOrder.Count}) does not match the playable pocket count ({playablePockets.Count}) for {variant} roulette.");
        }

        var uniquePockets = new HashSet<RouletteNumber>();
        foreach (var pocket in wheelOrder)
        {
            if (!uniquePockets.Add(pocket))
            {
                throw new InvalidOperationException($"Duplicate pocket '{pocket}' found in the {variant} wheel order.");
            }
        }

        foreach (var pocket in playablePockets)
        {
            if (!uniquePockets.Contains(pocket))
            {
                throw new InvalidOperationException($"Pocket '{pocket}' is missing from the {variant} wheel order.");
            }
        }
    }
}
