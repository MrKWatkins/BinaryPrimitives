using System.Runtime.CompilerServices;

namespace MrKWatkins.BinaryPrimitives;

/// <summary>
/// Extension methods for <see cref="Endian" />.
/// </summary>
public static class EndianExtensions
{
    /// <param name="endian">The endianness to use.</param>
    extension(Endian endian)
    {
        /// <summary>
        /// Composes an <see cref="Int24" /> from three bytes.
        /// </summary>
        /// <param name="byte0">The first byte.</param>
        /// <param name="byte1">The second byte.</param>
        /// <param name="byte2">The third byte.</param>
        /// <returns>The composed <see cref="Int24" /> value.</returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Int24 ToInt24(byte byte0, byte byte1, byte byte2) => Int24.FromBits(endian.ToUInt24(byte0, byte1, byte2));

        /// <summary>
        /// Composes a <see cref="UInt24" /> from three bytes.
        /// </summary>
        /// <param name="byte0">The first byte.</param>
        /// <param name="byte1">The second byte.</param>
        /// <param name="byte2">The third byte.</param>
        /// <returns>The composed <see cref="UInt24" /> value.</returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UInt24 ToUInt24(byte byte0, byte byte1, byte byte2) => endian == Endian.Little
                ? new UInt24((uint)(byte0 | (byte1 << 8) | (byte2 << 16)))
                : new UInt24((uint)(byte2 | (byte1 << 8) | (byte0 << 16)));

        /// <summary>
        /// Composes a <see cref="ushort" /> (UInt16) from two bytes.
        /// </summary>
        /// <param name="byte0">The first byte.</param>
        /// <param name="byte1">The second byte.</param>
        /// <returns>The composed <see cref="ushort" />.</returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ToUInt16(byte byte0, byte byte1) =>
            endian == Endian.Little
                ? (ushort)(byte0 | (byte1 << 8))
                : (ushort)(byte1 | (byte0 << 8));
    }
}