using System.Globalization;
using System.Numerics;

namespace MrKWatkins.BinaryPrimitives.Tests;

public sealed class Int24Tests
{
    [Test]
    public void Arithmetic()
    {
        var a = (Int24)(-27);
        var b = (Int24)5;
        ((int)(a + b)).Should().Equal(-22);
        ((int)(a - b)).Should().Equal(-32);
        ((int)(a * b)).Should().Equal(-135);
        ((int)(a / b)).Should().Equal(-5);
        ((int)(a % b)).Should().Equal(-2);
        ((int)-a).Should().Equal(27);
        ((int)+a).Should().Equal(-27);
        ((int)checked(a + b)).Should().Equal(-22);
        ((int)checked(a - b)).Should().Equal(-32);
        ((int)checked(a * b)).Should().Equal(-135);
        ((int)checked(a / b)).Should().Equal(-5);
        ((int)checked(-a)).Should().Equal(27);
        AssertThat.Invoking(() => a / Int24.Zero).Should().Throw<DivideByZeroException>();
    }

    [Test]
    public void Arithmetic_Overflow()
    {
        var min = Int24.MinValue;
        var max = Int24.MaxValue;
        ((int)min).Should().Equal(-8388608);
        ((int)max).Should().Equal(8388607);
        (max + Int24.One).Should().Equal(min);
        (min - Int24.One).Should().Equal(max);
        (max * max).Should().Equal(Int24.One);
        (-min).Should().Equal(min);
        (min / Int24.NegativeOne).Should().Equal(min);
        AssertThat.Invoking(() => checked(max + Int24.One)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(min - Int24.One)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(max * max)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(max * (Int24)2)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(-min)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(min / Int24.NegativeOne)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => Int24.Abs(min)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(++max)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => checked(--min)).Should().Throw<OverflowException>();
        (++max).Should().Equal(Int24.MinValue);
        (--min).Should().Equal(Int24.MaxValue);
    }

    [Test]
    public void CompareTo()
    {
        var a = Int24.NegativeOne;
        var b = Int24.Zero;
        (a < b).Should().BeTrue();
        (a <= b).Should().BeTrue();
        (b > a).Should().BeTrue();
        (b >= a).Should().BeTrue();
        (a == b).Should().BeFalse();
        (a != b).Should().BeTrue();
        a.Equals((object)Int24.NegativeOne).Should().BeTrue();
        a.Equals(b).Should().BeFalse();
        a.GetHashCode().Should().Equal(Int24.NegativeOne.GetHashCode());
        a.CompareTo(null).Should().Equal(1);
        a.CompareTo((object)b).Should().Equal(-1);
        AssertThat.Invoking(() => a.CompareTo("0")).Should().Throw<ArgumentException>();
    }

    [Test]
    public void Bitwise()
    {
        var all = Int24.NegativeOne;
        var high = Int24.MinValue;
        (~all).Should().Equal(Int24.Zero);
        (all & high).Should().Equal(high);
        (all ^ high).Should().Equal(Int24.MaxValue);
        (high | Int24.MaxValue).Should().Equal(all);
        (Int24.One << 23).Should().Equal(high);
        (all >> 1).Should().Equal(all);
        (all >>> 1).Should().Equal(Int24.MaxValue);
        (all >>> 24).Should().Equal(Int24.Zero);
        Int24.PopCount(all).Should().Equal((Int24)24);
        Int24.TrailingZeroCount(high).Should().Equal((Int24)23);
        Int24.TrailingZeroCount(Int24.Zero).Should().Equal((Int24)24);
        Int24.LeadingZeroCount(Int24.One).Should().Equal((Int24)23);
        Int24.LeadingZeroCount(Int24.Zero).Should().Equal((Int24)24);
        Int24.RotateLeft(high, 25).Should().Equal(Int24.One);
        Int24.RotateRight(Int24.One, 1).Should().Equal(high);
        Int24.RotateLeft(Int24.One, -1).Should().Equal(high);
        Int24.RotateRight(Int24.One, int.MinValue).Should().Equal((Int24)256);
        high.GetByteCount().Should().Equal(3);
        high.GetShortestBitLength().Should().Equal(24);
        all.GetShortestBitLength().Should().Equal(1);
        Int24.Zero.GetShortestBitLength().Should().Equal(0);
        Int24.MaxValue.GetShortestBitLength().Should().Equal(23);
    }

    [TestCase("-8388608", -8388608)]
    [TestCase("8388607", 8388607)]
    [TestCase("0", 0)]
    public void Parse(string text, int expected)
    {
        var culture = CultureInfo.InvariantCulture;
        var bytes = System.Text.Encoding.UTF8.GetBytes(text);
        var value = (Int24)expected;
        Int24.Parse(text, culture).Should().Equal(value);
        Int24.Parse(text.AsSpan(), culture).Should().Equal(value);
        Int24.Parse(bytes, culture).Should().Equal(value);
        Int24.TryParse(text, culture, out var result).Should().BeTrue();
        result.Should().Equal(value);
        Int24.TryParse(text.AsSpan(), culture, out result).Should().BeTrue();
        result.Should().Equal(value);
        Int24.TryParse(bytes, culture, out result).Should().BeTrue();
        result.Should().Equal(value);
        value.ToString(null, culture).Should().Equal(text);
        value.ToString().Should().Equal(expected.ToString(CultureInfo.CurrentCulture));
    }

    [TestCase("-8388609")]
    [TestCase("8388608")]
    public void Parse_Overflow(string text)
    {
        var culture = CultureInfo.InvariantCulture;
        var bytes = System.Text.Encoding.UTF8.GetBytes(text);
        AssertThat.Invoking(() => Int24.Parse(text, culture)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => Int24.Parse(text.AsSpan(), culture)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => Int24.Parse(bytes, culture)).Should().Throw<OverflowException>();
        Int24.TryParse(text, culture, out var value).Should().BeFalse();
        value.Should().Equal(Int24.Zero);
        Int24.TryParse(text.AsSpan(), culture, out value).Should().BeFalse();
        Int24.TryParse(bytes, culture, out value).Should().BeFalse();
    }

    [Test]
    public void TryFormat()
    {
        var culture = CultureInfo.InvariantCulture;
        Span<char> chars = stackalloc char[6];
        Span<byte> bytes = stackalloc byte[6];
        Int24.NegativeOne.TryFormat(chars, out var count, "X", culture).Should().BeTrue();
        count.Should().Equal(6);
        chars.ToString().Should().Equal("FFFFFF");
        Int24.MinValue.TryFormat(bytes, out count, "x", culture).Should().BeTrue();
        count.Should().Equal(6);
        Int24.Parse(bytes, NumberStyles.HexNumber, culture).Should().Equal(Int24.MinValue);
        Int24.Parse(chars, NumberStyles.HexNumber, culture).Should().Equal(Int24.NegativeOne);
        Int24.TryParse("FFFFFFFF", NumberStyles.HexNumber, culture, out _).Should().BeFalse();
        var binary = Int24.NegativeOne.ToString("B", culture);
        binary.Should().Equal(new string('1', 24));
        Int24.Parse(binary, NumberStyles.BinaryNumber, culture).Should().Equal(Int24.NegativeOne);
    }

    [Test]
    public void Conversions()
    {
        EqualOne((byte)1);
        ((byte)Int24.One).Should().Equal((byte)1);
        EqualOne((sbyte)1);
        ((sbyte)Int24.One).Should().Equal((sbyte)1);
        EqualOne((short)1);
        ((short)Int24.One).Should().Equal((short)1);
        EqualOne((ushort)1);
        ((ushort)Int24.One).Should().Equal((ushort)1);
        EqualOne((Int24)1);
        ((int)Int24.One).Should().Equal(1);
        EqualOne((Int24)(uint)1);
        ((uint)Int24.One).Should().Equal((uint)1);
        EqualOne((Int24)(long)1);
        ((long)Int24.One).Should().Equal((long)1);
        EqualOne((Int24)(ulong)1);
        ((ulong)Int24.One).Should().Equal((ulong)1);
        EqualOne((Int24)(nint)1);
        ((nint)Int24.One).Should().Equal((nint)1);
        EqualOne((Int24)(nuint)1);
        ((nuint)Int24.One).Should().Equal((nuint)1);
        EqualOne((Int24)(Half)1);
        EqualOne((Int24)(float)1);
        EqualOne((Int24)(double)1);
        EqualOne((Int24)(decimal)1);
        EqualOne((Int24)(UInt24)1);
        ((UInt24)Int24.One).Should().Equal((UInt24)1);

        AssertThat.Invoking(() => (Int24)8388608).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => (Int24)(-8388609)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => (Int24)double.NaN).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => (Int24)UInt24.MaxValue).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => (UInt24)Int24.NegativeOne).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => (byte)Int24.NegativeOne).Should().Throw<OverflowException>();

        static void EqualOne(Int24 number) => number.Should().Equal(Int24.One);
    }

    [Test]
    public void GenericMath()
    {
        Int24.CreateChecked(UInt24.One).Should().Equal(Int24.One);
        Int24.CreateSaturating(UInt24.MaxValue).Should().Equal(Int24.MaxValue);
        Int24.CreateTruncating(UInt24.MaxValue).Should().Equal(Int24.NegativeOne);
        Int24.CreateChecked(-3).Should().Equal((Int24)(-3));
        Int24.CreateSaturating(long.MinValue).Should().Equal(Int24.MinValue);
        Int24.CreateSaturating(ulong.MaxValue).Should().Equal(Int24.MaxValue);
        Int24.CreateTruncating(0xFFFFFF).Should().Equal(Int24.NegativeOne);
        int.CreateChecked(Int24.MinValue).Should().Equal(-8388608);
        byte.CreateSaturating(Int24.NegativeOne).Should().Equal(0);
        byte.CreateTruncating(Int24.NegativeOne).Should().Equal(255);
        AssertThat.Invoking(() => Int24.CreateChecked(8388608)).Should().Throw<OverflowException>();
        AssertThat.Invoking(() => byte.CreateChecked(Int24.NegativeOne)).Should().Throw<OverflowException>();
        Int24.Radix.Should().Equal(2);
        Int24.AdditiveIdentity.Should().Equal(Int24.Zero);
        Int24.MultiplicativeIdentity.Should().Equal(Int24.One);
        Int24.Abs(Int24.NegativeOne).Should().Equal(Int24.One);
        Int24.Log2((Int24)8).Should().Equal((Int24)3);
        Int24.Sign(Int24.MinValue).Should().Equal(-1);
        Int24.Clamp(Int24.MaxValue, Int24.Zero, Int24.One).Should().Equal(Int24.One);
        Int24.Max(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MaxValue);
        Int24.Min(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MinValue);
        Int24.MaxMagnitude(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MinValue);
        Int24.MinMagnitude(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MaxValue);
        Int24.MaxMagnitudeNumber(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MinValue);
        Int24.MinMagnitudeNumber(Int24.MinValue, Int24.MaxValue).Should().Equal(Int24.MaxValue);
        Int24.IsCanonical(Int24.NegativeOne).Should().BeTrue();
        Int24.IsComplexNumber(Int24.NegativeOne).Should().BeFalse();
        Int24.IsEvenInteger(Int24.NegativeOne).Should().BeFalse();
        Int24.IsFinite(Int24.NegativeOne).Should().BeTrue();
        Int24.IsImaginaryNumber(Int24.NegativeOne).Should().BeFalse();
        Int24.IsInfinity(Int24.NegativeOne).Should().BeFalse();
        Int24.IsInteger(Int24.NegativeOne).Should().BeTrue();
        Int24.IsNaN(Int24.NegativeOne).Should().BeFalse();
        Int24.IsNegative(Int24.NegativeOne).Should().BeTrue();
        Int24.IsNegativeInfinity(Int24.NegativeOne).Should().BeFalse();
        Int24.IsNormal(Int24.NegativeOne).Should().BeTrue();
        Int24.IsOddInteger(Int24.NegativeOne).Should().BeTrue();
        Int24.IsPositive(Int24.NegativeOne).Should().BeFalse();
        Int24.IsPositiveInfinity(Int24.NegativeOne).Should().BeFalse();
        Int24.IsRealNumber(Int24.NegativeOne).Should().BeTrue();
        Int24.IsSubnormal(Int24.NegativeOne).Should().BeFalse();
        Int24.IsZero(Int24.NegativeOne).Should().BeFalse();
        Int24.IsPow2(Int24.NegativeOne).Should().BeFalse();
    }

    [TestCase(true)]
    [TestCase(false)]
    public void TryReadEndian(bool big)
    {
        var data = new byte[3];
        var success = big ? Int24.MinValue.TryWriteBigEndian(data, out var written) : Int24.MinValue.TryWriteLittleEndian(data, out written);
        success.Should().BeTrue();
        written.Should().Equal(3);
        Read<Int24>(data, big, false).Should().Equal(Int24.MinValue);
        Read<Int24>(data, big, true).Should().BeNull();
        Read<Int24>([255], big, false).Should().Equal(Int24.NegativeOne);
        Read<Int24>([255], big, true).Should().Equal((Int24)255);
        Read<Int24>([255, 255, 255, 255], big, false).Should().Equal(Int24.NegativeOne);
        Read<Int24>([], big, false).Should().Equal(Int24.Zero);
        Read<Int24>([1, 2, 3, 4, 5], big, false).Should().BeNull();
        Int24.One.TryWriteBigEndian(data.AsSpan(1), out written).Should().BeFalse();
        written.Should().Equal(0);
        Int24.One.TryWriteLittleEndian(data.AsSpan(1), out written).Should().BeFalse();
        written.Should().Equal(0);

        static T? Read<T>(ReadOnlySpan<byte> source, bool bigEndian, bool unsigned)
            where T : struct, IBinaryInteger<T>
        {
            var ok = bigEndian ? T.TryReadBigEndian(source, unsigned, out var value) : T.TryReadLittleEndian(source, unsigned, out value);
            return ok ? value : null;
        }
    }
}