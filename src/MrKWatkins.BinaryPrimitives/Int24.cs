using System.Globalization;
using System.Numerics;

namespace MrKWatkins.BinaryPrimitives;

/// <summary>
/// A signed 24-bit two's complement integer.
/// </summary>
public readonly struct Int24 : IBinaryInteger<Int24>, ISignedNumber<Int24>, IMinMaxValue<Int24>
{
    private const int Minimum = -0x800000;
    private const int Maximum = 0x7FFFFF;
    private const int Mask = 0xFFFFFF;
    private readonly int value;

    // Keep the backing integer sign-extended after every wrapping operation.
    private Int24(int value) => this.value = value << 8 >> 8;

    [Pure]
    private static Int24 Checked(int value) =>
        value is >= Minimum and <= Maximum ? new Int24(value) : throw new OverflowException($"The value {value} is outside the range of Int24.");

    [Pure]
    internal static Int24 FromBits(UInt24 bits) => new(bits);

    internal UInt24 Bits => new((uint)(value & Mask));

    [Pure]
    private int FormattedValue(ReadOnlySpan<char> format) =>
        format is ['X' or 'x' or 'B' or 'b', ..] ? value & Mask : value;

    [Pure]
    private static bool Fits(int number, NumberStyles style) =>
        (style & (NumberStyles.AllowHexSpecifier | NumberStyles.AllowBinarySpecifier)) != 0
            ? number is >= 0 and <= Mask
            : number is >= Minimum and <= Maximum;

    /// <inheritdoc />
    public static Int24 MinValue => new(Minimum);

    /// <inheritdoc />
    public static Int24 MaxValue => new(Maximum);

    /// <inheritdoc />
    public static Int24 One => new(1);

    /// <inheritdoc />
    public static Int24 NegativeOne => new(-1);

    /// <inheritdoc />
    public static Int24 Zero => default;

    /// <inheritdoc />
    public static Int24 AdditiveIdentity => Zero;

    /// <inheritdoc />
    public static Int24 MultiplicativeIdentity => One;

    /// <inheritdoc />
    public static int Radix => 2;

    /// <inheritdoc />
    [Pure]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        Int24 other => CompareTo(other),
        _ => throw new ArgumentException("Object must be an Int24.", nameof(obj))
    };

    /// <inheritdoc />
    [Pure]
    public int CompareTo(Int24 other) => value.CompareTo(other.value);

    /// <inheritdoc />
    [Pure]
    public bool Equals(Int24 other) => value == other.value;

    /// <inheritdoc />
    [Pure]
    public override bool Equals(object? obj) => obj is Int24 other && Equals(other);

    /// <inheritdoc />
    [Pure]
    public override int GetHashCode() => value;

    /// <inheritdoc />
    [Pure]
    public override string ToString() => value.ToString(CultureInfo.CurrentCulture);

    /// <inheritdoc />
    [Pure]
    public string ToString(string? format, IFormatProvider? formatProvider) => FormattedValue(format).ToString(format, formatProvider);

    /// <inheritdoc />
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        FormattedValue(format).TryFormat(destination, out charsWritten, format, provider);

    /// <inheritdoc />
    public bool TryFormat(Span<byte> destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        FormattedValue(format).TryFormat(destination, out bytesWritten, format, provider);

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Integer, provider);

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        var number = int.Parse(s, style, provider);
        return Fits(number, style) ? new Int24(number) : throw new OverflowException("The value is outside the range of Int24.");
    }

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(string? s, IFormatProvider? provider, out Int24 result) =>
        TryParse(s, NumberStyles.Integer, provider, out result);

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="style">The permitted number styles.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Int24 result)
    {
        var success = int.TryParse(s, style, provider, out var number) && Fits(number, style);
        result = success ? new Int24(number) : default;
        return success;
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s, NumberStyles.Integer, provider);

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        var number = int.Parse(s, style, provider);
        return Fits(number, style) ? new Int24(number) : throw new OverflowException("The value is outside the range of Int24.");
    }

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Int24 result) =>
        TryParse(s, NumberStyles.Integer, provider, out result);

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="style">The permitted number styles.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Int24 result)
    {
        var success = int.TryParse(s, style, provider, out var number) && Fits(number, style);
        result = success ? new Int24(number) : default;
        return success;
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(utf8Text, NumberStyles.Integer, provider);

    /// <inheritdoc />
    [Pure]
    public static Int24 Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider)
    {
        var number = int.Parse(utf8Text, style, provider);
        return Fits(number, style) ? new Int24(number) : throw new OverflowException("The value is outside the range of Int24.");
    }

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="utf8Text">The text to parse.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Int24 result) =>
        TryParse(utf8Text, NumberStyles.Integer, provider, out result);

    /// <summary>
    /// Tries to parse a signed 24-bit integer.
    /// </summary>
    /// <param name="utf8Text">The text to parse.</param>
    /// <param name="style">The permitted number styles.</param>
    /// <param name="provider">The culture used to interpret the text.</param>
    /// <param name="result">The parsed value, or zero on failure.</param>
    /// <returns>Whether the text represents a valid value.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out Int24 result)
    {
        var success = int.TryParse(utf8Text, style, provider, out var number) && Fits(number, style);
        result = success ? new Int24(number) : default;
        return success;
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 operator +(Int24 left, Int24 right) => new(left.value + right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked +(Int24 left, Int24 right) => Checked(left.value + right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator -(Int24 left, Int24 right) => new(left.value - right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked -(Int24 left, Int24 right) => Checked(left.value - right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator *(Int24 left, Int24 right) => new(unchecked(left.value * right.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked *(Int24 left, Int24 right) => Checked(checked(left.value * right.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 operator /(Int24 left, Int24 right) => new(left.value / right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked /(Int24 left, Int24 right) => Checked(left.value / right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator %(Int24 left, Int24 right) => new(left.value % right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator &(Int24 left, Int24 right) => new(left.value & right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator |(Int24 left, Int24 right) => new(left.value | right.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator ^(Int24 left, Int24 right) => new(left.value ^ right.value);

    /// <inheritdoc />
    [Pure]
    public static bool operator ==(Int24 left, Int24 right) => left.value == right.value;

    /// <inheritdoc />
    [Pure]
    public static bool operator !=(Int24 left, Int24 right) => left.value != right.value;

    /// <inheritdoc />
    [Pure]
    public static bool operator <(Int24 left, Int24 right) => left.value < right.value;

    /// <inheritdoc />
    [Pure]
    public static bool operator >(Int24 left, Int24 right) => left.value > right.value;

    /// <inheritdoc />
    [Pure]
    public static bool operator <=(Int24 left, Int24 right) => left.value <= right.value;

    /// <inheritdoc />
    [Pure]
    public static bool operator >=(Int24 left, Int24 right) => left.value >= right.value;

    /// <inheritdoc />
    [Pure]
    public static Int24 operator ++(Int24 value) => new(value.value + 1);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked ++(Int24 value) => Checked(value.value + 1);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator --(Int24 value) => new(value.value - 1);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked --(Int24 value) => Checked(value.value - 1);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator -(Int24 value) => new(-value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator checked -(Int24 value) => Checked(-value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator +(Int24 value) => new(value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator ~(Int24 value) => new(~value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator <<(Int24 value, int shiftAmount) => new(value.value << shiftAmount);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator >>(Int24 value, int shiftAmount) => new(value.value >> shiftAmount);

    /// <inheritdoc />
    [Pure]
    public static Int24 operator >>>(Int24 value, int shiftAmount) => new((value.value & Mask) >>> shiftAmount);

    /// <summary>
    /// Converts a <see cref="byte" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static implicit operator Int24(byte value) => new(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="byte" />.
    /// </summary>
    [Pure]
    public static explicit operator byte(Int24 value) => checked((byte)value.value);

    /// <summary>
    /// Converts a <see cref="sbyte" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static implicit operator Int24(sbyte value) => new(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="sbyte" />.
    /// </summary>
    [Pure]
    public static explicit operator sbyte(Int24 value) => checked((sbyte)value.value);

    /// <summary>
    /// Converts a <see cref="short" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static implicit operator Int24(short value) => new(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="short" />.
    /// </summary>
    [Pure]
    public static explicit operator short(Int24 value) => checked((short)value.value);

    /// <summary>
    /// Converts a <see cref="ushort" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static implicit operator Int24(ushort value) => new(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="ushort" />.
    /// </summary>
    [Pure]
    public static explicit operator ushort(Int24 value) => checked((ushort)value.value);

    /// <summary>
    /// Converts a <see cref="int" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(int value) => Checked(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="int" />.
    /// </summary>
    [Pure]
    public static implicit operator int(Int24 value) => value.value;

    /// <summary>
    /// Converts a <see cref="uint" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(uint value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="uint" />.
    /// </summary>
    [Pure]
    public static explicit operator uint(Int24 value) => checked((uint)value.value);

    /// <summary>
    /// Converts a <see cref="long" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(long value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="long" />.
    /// </summary>
    [Pure]
    public static implicit operator long(Int24 value) => value.value;

    /// <summary>
    /// Converts a <see cref="ulong" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(ulong value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="ulong" />.
    /// </summary>
    [Pure]
    public static explicit operator ulong(Int24 value) => checked((ulong)value.value);

    /// <summary>
    /// Converts a <see cref="nint" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(nint value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="nint" />.
    /// </summary>
    [Pure]
    public static implicit operator nint(Int24 value) => value.value;

    /// <summary>
    /// Converts a <see cref="nuint" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(nuint value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="nuint" />.
    /// </summary>
    [Pure]
    public static explicit operator nuint(Int24 value) => checked((nuint)value.value);

    /// <summary>
    /// Converts a <see cref="Half" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(Half value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a <see cref="float" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(float value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a <see cref="double" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(double value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a <see cref="decimal" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(decimal value) => Checked(checked((int)value));

    /// <summary>
    /// Converts a <see cref="UInt24" /> to a signed 24-bit integer.
    /// </summary>
    [Pure]
    public static explicit operator Int24(UInt24 value) => Checked(value);

    /// <summary>
    /// Converts a signed 24-bit integer to <see cref="UInt24" />.
    /// </summary>
    [Pure]
    public static explicit operator UInt24(Int24 value) => checked((UInt24)value.value);

    /// <inheritdoc />
    [Pure]
    public static bool IsCanonical(Int24 value) => true;

    /// <inheritdoc />
    [Pure]
    public static bool IsComplexNumber(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsEvenInteger(Int24 value) => int.IsEvenInteger(value.value);

    /// <inheritdoc />
    [Pure]
    public static bool IsFinite(Int24 value) => true;

    /// <inheritdoc />
    [Pure]
    public static bool IsImaginaryNumber(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsInfinity(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsInteger(Int24 value) => true;

    /// <inheritdoc />
    [Pure]
    public static bool IsNaN(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsNegative(Int24 value) => value.value < 0;

    /// <inheritdoc />
    [Pure]
    public static bool IsNegativeInfinity(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsNormal(Int24 value) => value.value != 0;

    /// <inheritdoc />
    [Pure]
    public static bool IsOddInteger(Int24 value) => int.IsOddInteger(value.value);

    /// <inheritdoc />
    [Pure]
    public static bool IsPositive(Int24 value) => value.value >= 0;

    /// <inheritdoc />
    [Pure]
    public static bool IsPositiveInfinity(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsRealNumber(Int24 value) => true;

    /// <inheritdoc />
    [Pure]
    public static bool IsSubnormal(Int24 value) => false;

    /// <inheritdoc />
    [Pure]
    public static bool IsZero(Int24 value) => value.value == 0;

    /// <inheritdoc />
    [Pure]
    public static bool IsPow2(Int24 value) => int.IsPow2(value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 Max(Int24 x, Int24 y) => new(int.Max(x.value, y.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 Min(Int24 x, Int24 y) => new(int.Min(x.value, y.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 MaxMagnitude(Int24 x, Int24 y) => new(int.MaxMagnitude(x.value, y.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 MinMagnitude(Int24 x, Int24 y) => new(int.MinMagnitude(x.value, y.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 MaxMagnitudeNumber(Int24 x, Int24 y) => MaxMagnitude(x, y);

    /// <inheritdoc />
    [Pure]
    public static Int24 MinMagnitudeNumber(Int24 x, Int24 y) => MinMagnitude(x, y);

    /// <inheritdoc />
    [Pure]
    public static Int24 Abs(Int24 value) => Checked(Math.Abs(value.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 Clamp(Int24 value, Int24 min, Int24 max) => new(Math.Clamp(value.value, min.value, max.value));

    /// <inheritdoc />
    [Pure]
    public static int Sign(Int24 value) => Math.Sign(value.value);

    /// <inheritdoc />
    [Pure]
    public static Int24 Log2(Int24 value) => new(int.Log2(value.value));

    /// <inheritdoc />
    [Pure]
    public static Int24 LeadingZeroCount(Int24 value) => new(int.LeadingZeroCount(value.value & Mask) - 8);

    /// <inheritdoc />
    [Pure]
    public static Int24 TrailingZeroCount(Int24 value) => new(Math.Min(int.TrailingZeroCount(value.value), 24));

    /// <inheritdoc />
    [Pure]
    public static Int24 PopCount(Int24 value) => new(int.PopCount(value.value & Mask));

    /// <inheritdoc />
    [Pure]
    public static Int24 RotateLeft(Int24 value, int rotateAmount)
    {
        var shift = ((rotateAmount % 24) + 24) % 24;
        var bits = value.value & Mask;
        return new Int24((bits << shift) | (bits >> (24 - shift)));
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 RotateRight(Int24 value, int rotateAmount) => RotateLeft(value, -(rotateAmount % 24));

    /// <inheritdoc />
    [Pure]
    public int GetByteCount() => 3;

    /// <inheritdoc />
    [Pure]
    public int GetShortestBitLength() => value < 0 ? 33 - int.LeadingZeroCount(~value) : 32 - int.LeadingZeroCount(value);

    /// <inheritdoc />
    public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten) => Bits.TryWriteBigEndian(destination, out bytesWritten);

    /// <inheritdoc />
    static bool IBinaryInteger<Int24>.TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out Int24 value) =>
        TryRead<int>(source, isUnsigned, Endian.Big, out value);

    /// <inheritdoc />
    public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten) => Bits.TryWriteLittleEndian(destination, out bytesWritten);

    /// <inheritdoc />
    static bool IBinaryInteger<Int24>.TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out Int24 value) =>
        TryRead<int>(source, isUnsigned, Endian.Little, out value);

    private static bool TryRead<T>(ReadOnlySpan<byte> source, bool isUnsigned, Endian endian, out Int24 value)
        where T : IBinaryInteger<T>
    {
        var success = endian == Endian.Big
            ? T.TryReadBigEndian(source, isUnsigned, out var number)
            : T.TryReadLittleEndian(source, isUnsigned, out number);
        var decoded = success ? int.CreateChecked(number) : 0;
        success &= decoded is >= Minimum and <= Maximum;
        value = success ? new Int24(decoded) : default;
        return success;
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 CreateChecked<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        Checked(int.CreateChecked(value));

    static bool INumberBase<Int24>.TryConvertFromChecked<TOther>(TOther value, out Int24 result)
    {
        try
        {
            result = CreateChecked(value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }

    static bool INumberBase<Int24>.TryConvertToChecked<TOther>(Int24 value, [MaybeNullWhen(false)] out TOther result)
    {
        try
        {
            result = TOther.CreateChecked(value.value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 CreateSaturating<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        new(Math.Clamp(int.CreateSaturating(value), Minimum, Maximum));

    static bool INumberBase<Int24>.TryConvertFromSaturating<TOther>(TOther value, out Int24 result)
    {
        try
        {
            result = CreateSaturating(value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }

    static bool INumberBase<Int24>.TryConvertToSaturating<TOther>(Int24 value, [MaybeNullWhen(false)] out TOther result)
    {
        try
        {
            result = TOther.CreateSaturating(value.value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }

    /// <inheritdoc />
    [Pure]
    public static Int24 CreateTruncating<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        new(int.CreateTruncating(value));

    static bool INumberBase<Int24>.TryConvertFromTruncating<TOther>(TOther value, out Int24 result)
    {
        try
        {
            result = CreateTruncating(value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }

    static bool INumberBase<Int24>.TryConvertToTruncating<TOther>(Int24 value, [MaybeNullWhen(false)] out TOther result)
    {
        try
        {
            result = TOther.CreateTruncating(value.value);
            return true;
        }
        catch (NotSupportedException)
        {
            result = default;
            return false;
        }
    }
}