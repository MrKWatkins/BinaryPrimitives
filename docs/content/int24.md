# Int24

`Int24` represents a signed integer from −8,388,608 to 8,388,607. It implements `IBinaryInteger<Int24>`, `ISignedNumber<Int24>` and `IMinMaxValue<Int24>`.

## Read and write three bytes

```csharp
byte[] bytes = [0xFE, 0xFF, 0xFF];
Int24 displacement = bytes.GetInt24(0);
int offset = displacement; // -2
bytes.SetInt24(0, Int24.MinValue, Endian.Big);
```

The default byte order is little-endian. Bit 23 is the sign bit. The example writes `80 00 00` in big-endian order.
Use the [byte container methods](reading-and-writing.md) or [stream methods](streams.md) for the three-byte representation. The struct stores an `int` internally.

## Arithmetic and conversions

Checked arithmetic throws `OverflowException` outside the signed range. Unchecked arithmetic wraps to 24 bits.
Narrowing casts check the range. Use `CreateSaturating` to clamp a value or `CreateTruncating` to keep its low 24 bits.

```csharp
Int24 wrapped = Int24.MaxValue + Int24.One;
Int24 clamped = Int24.CreateSaturating(9000000);
UInt24 bits = UInt24.CreateTruncating(Int24.NegativeOne);
```

The results are `Int24.MinValue`, `Int24.MaxValue` and [`UInt24.MaxValue`](uint24.md) respectively.

## Text

Decimal text uses the signed value. Hexadecimal and binary formats use the 24-bit pattern.
For example, `Int24.NegativeOne.ToString("X", null)` returns `FFFFFF`. Parse it with `NumberStyles.HexNumber` to recover −1.
