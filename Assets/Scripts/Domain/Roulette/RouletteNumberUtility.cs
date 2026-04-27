using System.Collections.Generic;

public static class RouletteNumberUtility //TODO refactor RouletteRuleset to use this instead of hardcoded values
{
    public const int DoubleZeroEncodedValue = -1;
    public const int SingleZeroEncodedValue = 0;
    public const int MinRegularValue = 1;
    public const int MaxRegularValue = 36;

    private static readonly HashSet<int> RedNumbers = new()
    {
        1, 3, 5, 7, 9,
        12, 14, 16, 18,
        19, 21, 23, 25, 27,
        30, 32, 34, 36,
    };

    public static bool IsValidEuropeanNumber(int encodedValue)
    {
        return encodedValue >= SingleZeroEncodedValue && encodedValue <= MaxRegularValue;
    }

    public static bool IsValidEuropeanNumber(RouletteNumber pocket)
    {
        return IsValidEuropeanNumber(pocket.EncodedValue);
    }

    public static bool IsValidAmericanNumber(int encodedValue)
    {
        return encodedValue == DoubleZeroEncodedValue || IsValidEuropeanNumber(encodedValue);
    }

    public static bool IsValidAmericanNumber(RouletteNumber pocket)
    {
        return IsValidAmericanNumber(pocket.EncodedValue);
    }

    public static bool IsZero(RouletteNumber pocket)
    {
        return pocket.IsZeroPocket;
    }

    public static bool IsRed(RouletteNumber pocket)
    {
        return IsRed(pocket.EncodedValue);
    }

    public static bool IsRed(int number)
    {
        return RedNumbers.Contains(number);
    }

    public static bool IsBlack(RouletteNumber pocket)
    {
        return IsBlack(pocket.EncodedValue);
    }

    public static bool IsBlack(int number)
    {
        return number >= MinRegularValue && number <= MaxRegularValue && !RedNumbers.Contains(number);
    }

    public static RouletteColor GetColor(RouletteNumber pocket)
    {
        if (pocket.IsZeroPocket)
        {
            return RouletteColor.Green;
        }

        return RedNumbers.Contains(pocket.EncodedValue) ? RouletteColor.Red : RouletteColor.Black;
    }
}
