using System.Collections.Generic;

public static class RouletteBetCatalogBuilder
{
    public static RouletteBetCatalog Build(RouletteVariant variant)
    {
        var definitions = new List<BetDefinition>(160);

        AddStraightBets(variant, definitions);
        AddSplitBets(variant, definitions);
        AddStreetBets(definitions);
        AddCornerBets(definitions);
        AddSixLineBets(definitions);
        AddOutsideBets(definitions);

        return new RouletteBetCatalog(definitions);
    }

    private static void AddStraightBets(RouletteVariant variant, List<BetDefinition> definitions)
    {
        definitions.Add(CreateDefinition("straight:0", BetKind.Straight, "Straight 0", RouletteNumber.Zero));

        for (var number = 1; number <= 36; number++)
        {
            var pocket = RouletteNumber.Create(number);
            definitions.Add(CreateDefinition($"straight:{number}", BetKind.Straight, $"Straight {number}", pocket));
        }

        if (variant == RouletteVariant.American)
        {
            definitions.Add(CreateDefinition("straight:00", BetKind.Straight, "Straight 00", RouletteNumber.DoubleZero));
        }
    }

    private static void AddSplitBets(RouletteVariant variant, List<BetDefinition> definitions)
    {
        for (var rowStart = 1; rowStart <= 34; rowStart += 3)
        {
            definitions.Add(CreateDefinition(
                $"split:{rowStart}-{rowStart + 1}",
                BetKind.Split,
                $"Split {rowStart}/{rowStart + 1}",
                RouletteNumber.Create(rowStart),
                RouletteNumber.Create(rowStart + 1)));

            definitions.Add(CreateDefinition(
                $"split:{rowStart + 1}-{rowStart + 2}",
                BetKind.Split,
                $"Split {rowStart + 1}/{rowStart + 2}",
                RouletteNumber.Create(rowStart + 1),
                RouletteNumber.Create(rowStart + 2)));
        }

        for (var column = 1; column <= 3; column++)
        {
            for (var row = 0; row < 11; row++)
            {
                var startNumber = column + (row * 3);
                definitions.Add(CreateDefinition(
                    $"split:{startNumber}-{startNumber + 3}",
                    BetKind.Split,
                    $"Split {startNumber}/{startNumber + 3}",
                    RouletteNumber.Create(startNumber),
                    RouletteNumber.Create(startNumber + 3)));
            }
        }

        definitions.Add(CreateDefinition("split:0-1", BetKind.Split, "Split 0/1", RouletteNumber.Zero, RouletteNumber.Create(1)));
        definitions.Add(CreateDefinition("split:0-2", BetKind.Split, "Split 0/2", RouletteNumber.Zero, RouletteNumber.Create(2)));

        if (variant == RouletteVariant.European)
        {
            definitions.Add(CreateDefinition("split:0-3", BetKind.Split, "Split 0/3", RouletteNumber.Zero, RouletteNumber.Create(3)));
        }
        else
        {
            definitions.Add(CreateDefinition("split:0-00", BetKind.Split, "Split 0/00", RouletteNumber.Zero, RouletteNumber.DoubleZero));
            definitions.Add(CreateDefinition("split:00-2", BetKind.Split, "Split 00/2", RouletteNumber.DoubleZero, RouletteNumber.Create(2)));
            definitions.Add(CreateDefinition("split:00-3", BetKind.Split, "Split 00/3", RouletteNumber.DoubleZero, RouletteNumber.Create(3)));
        }
    }

    private static void AddStreetBets(List<BetDefinition> definitions)
    {
        for (var rowStart = 1; rowStart <= 34; rowStart += 3)
        {
            definitions.Add(CreateDefinition(
                $"street:{rowStart}-{rowStart + 1}-{rowStart + 2}",
                BetKind.Street,
                $"Street {rowStart}-{rowStart + 2}",
                RouletteNumber.Create(rowStart),
                RouletteNumber.Create(rowStart + 1),
                RouletteNumber.Create(rowStart + 2)));
        }
    }

    private static void AddCornerBets(List<BetDefinition> definitions)
    {
        for (var rowStart = 1; rowStart <= 31; rowStart += 3)
        {
            definitions.Add(CreateDefinition(
                $"corner:{rowStart}-{rowStart + 1}-{rowStart + 3}-{rowStart + 4}",
                BetKind.Corner,
                $"Corner {rowStart}/{rowStart + 1}/{rowStart + 3}/{rowStart + 4}",
                RouletteNumber.Create(rowStart),
                RouletteNumber.Create(rowStart + 1),
                RouletteNumber.Create(rowStart + 3),
                RouletteNumber.Create(rowStart + 4)));

            definitions.Add(CreateDefinition(
                $"corner:{rowStart + 1}-{rowStart + 2}-{rowStart + 4}-{rowStart + 5}",
                BetKind.Corner,
                $"Corner {rowStart + 1}/{rowStart + 2}/{rowStart + 4}/{rowStart + 5}",
                RouletteNumber.Create(rowStart + 1),
                RouletteNumber.Create(rowStart + 2),
                RouletteNumber.Create(rowStart + 4),
                RouletteNumber.Create(rowStart + 5)));
        }
    }

    private static void AddSixLineBets(List<BetDefinition> definitions)
    {
        for (var rowStart = 1; rowStart <= 31; rowStart += 3)
        {
            definitions.Add(CreateDefinition(
                $"sixline:{rowStart}-{rowStart + 5}",
                BetKind.SixLine,
                $"Six Line {rowStart}-{rowStart + 5}",
                RouletteNumber.Create(rowStart),
                RouletteNumber.Create(rowStart + 1),
                RouletteNumber.Create(rowStart + 2),
                RouletteNumber.Create(rowStart + 3),
                RouletteNumber.Create(rowStart + 4),
                RouletteNumber.Create(rowStart + 5)));
        }
    }

    private static void AddOutsideBets(List<BetDefinition> definitions)
    {
        var redPockets = new List<RouletteNumber>(18);
        var blackPockets = new List<RouletteNumber>(18);
        var evenPockets = new List<RouletteNumber>(18);
        var oddPockets = new List<RouletteNumber>(18);
        var lowPockets = new List<RouletteNumber>(18);
        var highPockets = new List<RouletteNumber>(18);
        var dozen1 = new List<RouletteNumber>(12);
        var dozen2 = new List<RouletteNumber>(12);
        var dozen3 = new List<RouletteNumber>(12);
        var column1 = new List<RouletteNumber>(12);
        var column2 = new List<RouletteNumber>(12);
        var column3 = new List<RouletteNumber>(12);

        for (var number = 1; number <= 36; number++)
        {
            var pocket = RouletteNumber.Create(number);
            var color = RouletteNumberUtility.GetColor(pocket);
            if (color == RouletteColor.Red)
            {
                redPockets.Add(pocket);
            }
            else
            {
                blackPockets.Add(pocket);
            }

            if ((number & 1) == 0)
            {
                evenPockets.Add(pocket);
            }
            else
            {
                oddPockets.Add(pocket);
            }

            if (number <= 18)
            {
                lowPockets.Add(pocket);
            }
            else
            {
                highPockets.Add(pocket);
            }

            if (number <= 12)
            {
                dozen1.Add(pocket);
            }
            else if (number <= 24)
            {
                dozen2.Add(pocket);
            }
            else
            {
                dozen3.Add(pocket);
            }

            switch (((number - 1) % 3) + 1)
            {
                case 1:
                    column1.Add(pocket);
                    break;
                case 2:
                    column2.Add(pocket);
                    break;
                default:
                    column3.Add(pocket);
                    break;
            }
        }

        definitions.Add(CreateDefinition("outside:red", BetKind.RedBlack, "Red", redPockets));
        definitions.Add(CreateDefinition("outside:black", BetKind.RedBlack, "Black", blackPockets));
        definitions.Add(CreateDefinition("outside:even", BetKind.EvenOdd, "Even", evenPockets));
        definitions.Add(CreateDefinition("outside:odd", BetKind.EvenOdd, "Odd", oddPockets));
        definitions.Add(CreateDefinition("outside:low", BetKind.HighLow, "1-18", lowPockets));
        definitions.Add(CreateDefinition("outside:high", BetKind.HighLow, "19-36", highPockets));
        definitions.Add(CreateDefinition("outside:dozen1", BetKind.Dozen, "1st 12", dozen1));
        definitions.Add(CreateDefinition("outside:dozen2", BetKind.Dozen, "2nd 12", dozen2));
        definitions.Add(CreateDefinition("outside:dozen3", BetKind.Dozen, "3rd 12", dozen3));
        definitions.Add(CreateDefinition("outside:column1", BetKind.Column, "Column 1", column1));
        definitions.Add(CreateDefinition("outside:column2", BetKind.Column, "Column 2", column2));
        definitions.Add(CreateDefinition("outside:column3", BetKind.Column, "Column 3", column3));
    }

    private static BetDefinition CreateDefinition(string id, BetKind kind, string displayName, params RouletteNumber[] coveredPockets)
    {
        return new BetDefinition(id, kind, displayName, RoulettePayoutUtility.GetPayoutMultiplier(kind), coveredPockets);
    }

    private static BetDefinition CreateDefinition(
        string id,
        BetKind kind,
        string displayName,
        IReadOnlyList<RouletteNumber> coveredPockets)
    {
        return new BetDefinition(id, kind, displayName, RoulettePayoutUtility.GetPayoutMultiplier(kind), coveredPockets);
    }
}
