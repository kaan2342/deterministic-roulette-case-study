using System;
using System.Globalization;

public readonly struct RouletteNumber : IEquatable<RouletteNumber>
{
    private readonly int _encodedValue;

    private RouletteNumber(int encodedValue)
    {
        _encodedValue = encodedValue;
    }

    public static RouletteNumber Zero => new(RouletteNumberUtility.SingleZeroEncodedValue);
    public static RouletteNumber DoubleZero => new(RouletteNumberUtility.DoubleZeroEncodedValue);
    public bool IsDoubleZero => _encodedValue == RouletteNumberUtility.DoubleZeroEncodedValue;
    public bool IsZero => _encodedValue == RouletteNumberUtility.SingleZeroEncodedValue;
    public bool IsZeroPocket => IsZero || IsDoubleZero;
    public int EncodedValue => _encodedValue;

    public string Label => IsDoubleZero ? "00" : _encodedValue.ToString(CultureInfo.InvariantCulture);

    public static RouletteNumber Create(int encodedValue)
    {
        return new RouletteNumber(encodedValue);
    }

    public static bool TryParse(string value, out RouletteNumber number)
    {
        number = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmed = value.Trim();
        if (string.Equals(trimmed, "00", StringComparison.Ordinal))
        {
            number = DoubleZero;
            return true;
        }

        if (!int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedValue))
        {
            return false;
        }

        if (!IsSupportedEncodedValue(parsedValue))
        {
            return false;
        }

        number = new RouletteNumber(parsedValue);
        return true;
    }

    public override string ToString()
    {
        return Label;
    }

    public bool Equals(RouletteNumber other)
    {
        return _encodedValue == other._encodedValue;
    }

    public override bool Equals(object obj)
    {
        return obj is RouletteNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _encodedValue;
    }

    public static bool operator ==(RouletteNumber left, RouletteNumber right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(RouletteNumber left, RouletteNumber right)
    {
        return !left.Equals(right);
    }

    private static bool IsSupportedEncodedValue(int value)
    {
        return value == RouletteNumberUtility.DoubleZeroEncodedValue || (value >= RouletteNumberUtility.SingleZeroEncodedValue && value <= RouletteNumberUtility.MaxRegularValue);
    }
}
