using System.Runtime.InteropServices;

namespace Net.Mqtt.Benchmarks.Extensions;

public static partial class TopicHelpersV14
{
    public static bool IsValidFilter(ReadOnlySpan<byte> filter)
    {
        if (filter.IsEmpty) return false;

        var lastIndex = filter.Length - 1;

        for (var i = 0; i < filter.Length; i++)
        {
            switch (filter[i])
            {
                case (byte)'+' when i > 0 && filter[i - 1] != '/' || i < lastIndex && filter[i + 1] != '/':
                case (byte)'#' when i != lastIndex || i > 0 && filter[i - 1] != '/':
                    return false;
            }
        }

        return true;
    }

    public static bool TopicMatches(ReadOnlySpan<byte> topic, ReadOnlySpan<byte> filter)
    {
        var topicLen = (nuint)topic.Length;
        var filterLen = (nuint)filter.Length;

        if (topicLen == 0 || filterLen == 0) return false;

        ref var topicRef = ref MemoryMarshal.GetReference(topic);
        ref var filterRef = ref MemoryMarshal.GetReference(filter);

        do
        {
            Debug.Assert(topicLen > 0, $"{nameof(topicLen)} cannot be 0 at this stage");
            Debug.Assert(filterLen > 0, $"{nameof(filterLen)} cannot be 0 at this stage");

            if (filterRef == topicRef)
            {
                var offset = CommonPrefixLength(ref topicRef, ref filterRef, length: Math.Min(topicLen, filterLen));

                filterLen -= offset;
                topicLen -= offset;

                if (filterLen == 0) return topicLen == 0;

                filterRef = ref Unsafe.AddByteOffset(ref filterRef, offset);
                topicRef = ref Unsafe.AddByteOffset(ref topicRef, offset);
            }

            var b = filterRef;

            if (b == '+')
            {
                var offset = FirstSegmentLength(ref topicRef, topicLen);

                topicLen -= offset;
                topicRef = ref Unsafe.AddByteOffset(ref topicRef, offset);

                filterLen -= 1;
                filterRef = ref Unsafe.AddByteOffset(ref filterRef, 1);
            }
            else
            {
                return b == '#' || b == '/' && topicLen == 0 && filterLen == 2 && Unsafe.AddByteOffset(ref filterRef, 1) == '#';
            }

            if (topicLen == 0)
            {
                return filterLen == 0 || filterLen == 2 && filterRef == '/' && Unsafe.AddByteOffset(ref filterRef, 1) == '#';
            }
        } while (filterLen > 0);

        return false;
    }

    internal static nuint CommonPrefixLength(ref byte left, ref byte right, nuint length)
    {
        nuint i = 0;
        uint mask;

        if (Vector256.IsHardwareAccelerated && length >= (nuint)Vector256<byte>.Count)
        {
            do
            {
                mask = Vector256.Equals(Vector256.LoadUnsafe(ref left, i), Vector256.LoadUnsafe(ref right, i)).ExtractMostSignificantBits();
                if (mask != 0xFFFF_FFFFu) goto ret_add_mask_tzc;
                i += (nuint)Vector256<byte>.Count;
            } while (i < length - (nuint)Vector256<byte>.Count);

            i = length - (nuint)Vector256<byte>.Count;
            mask = Vector256.Equals(Vector256.LoadUnsafe(ref left, i), Vector256.LoadUnsafe(ref right, i)).ExtractMostSignificantBits();
            if (mask != 0xFFFF_FFFFu) goto ret_add_mask_tzc;
            i += (nuint)Vector256<byte>.Count;
        }
        else if (Vector128.IsHardwareAccelerated && length >= (nuint)Vector128<byte>.Count)
        {
            do
            {
                mask = Vector128.Equals(Vector128.LoadUnsafe(ref left, i), Vector128.LoadUnsafe(ref right, i)).ExtractMostSignificantBits();
                if (mask != 0xFFFFu) goto ret_add_mask_tzc;
                i += (nuint)Vector128<byte>.Count;
            } while (i < length - (nuint)Vector128<byte>.Count);

            i = length - (nuint)Vector128<byte>.Count;
            mask = Vector128.Equals(Vector128.LoadUnsafe(ref left, i), Vector128.LoadUnsafe(ref right, i)).ExtractMostSignificantBits();
            if (mask != 0xFFFFu) goto ret_add_mask_tzc;
            i += (nuint)Vector128<byte>.Count;
        }
        else if (length >= (nuint)nuint.Size)
        {
            nuint x;
            do
            {
                x = BitXor<nuint>(ref left, ref right, i);
                if (x != 0)
                    return i + LeadingZeroByteCount(x);
                i += (nuint)nuint.Size;
            } while (i < length - (nuint)nuint.Size);

            i = length - (nuint)nuint.Size;
            x = BitXor<nuint>(ref left, ref right, i);
            if (x != 0)
                return i + LeadingZeroByteCount(x);
            i += (nuint)nuint.Size;
        }
        else
        {
            if (nuint.Size == sizeof(ulong) && length >= sizeof(uint))
            {
                var x = BitXor<uint>(ref left, ref right, i);
                if (x != 0)
                    return LeadingZeroByteCount(x);
                i += sizeof(uint);
            }

            for (; i < length; i++)
            {
                if (Unsafe.AddByteOffset(ref left, i) != Unsafe.AddByteOffset(ref right, i))
                    break;
            }
        }

        return i;
    ret_add_mask_tzc:
        return i + uint.TrailingZeroCount(~mask);
    }

    internal static nuint FirstSegmentLength(ref byte source, nuint length)
    {
        const byte separator = (byte)'/';

        nuint i = 0;
        uint mask;

        if (Vector256.IsHardwareAccelerated && length >= (nuint)Vector256<byte>.Count)
        {
            do
            {
                mask = Vector256.Equals(Vector256.LoadUnsafe(ref source, i), Vector256.Create(separator)).ExtractMostSignificantBits();
                if (mask != 0x0u) goto ret_add_mask_tzc;
                i += (nuint)Vector256<byte>.Count;
            } while (i < length - (nuint)Vector256<byte>.Count);

            i = length - (nuint)Vector256<byte>.Count;
            mask = Vector256.Equals(Vector256.LoadUnsafe(ref source, i), Vector256.Create(separator)).ExtractMostSignificantBits();
            if (mask != 0x0u) goto ret_add_mask_tzc;
            i += (nuint)Vector256<byte>.Count;
        }
        else if (Vector128.IsHardwareAccelerated && length >= (nuint)Vector128<byte>.Count)
        {
            do
            {
                mask = Vector128.Equals(Vector128.LoadUnsafe(ref source, i), Vector128.Create(separator)).ExtractMostSignificantBits();
                if (mask != 0x0u) goto ret_add_mask_tzc;
                i += (nuint)Vector128<byte>.Count;
            } while (i < length - (nuint)Vector128<byte>.Count);

            i = length - (nuint)Vector128<byte>.Count;
            mask = Vector128.Equals(Vector128.LoadUnsafe(ref source, i), Vector128.Create(separator)).ExtractMostSignificantBits();
            if (mask != 0x0u) goto ret_add_mask_tzc;
            i += (nuint)Vector128<byte>.Count;
        }
        else
        {
            if (length >= 4)
            {
                for (; i <= length - 4; i += 4)
                {
                    if (Unsafe.AddByteOffset(ref source, i + 0) == separator) goto ret;
                    if (Unsafe.AddByteOffset(ref source, i + 1) == separator) return i + 1;
                    if (Unsafe.AddByteOffset(ref source, i + 2) == separator) return i + 2;
                    if (Unsafe.AddByteOffset(ref source, i + 3) == separator) return i + 3;
                }
            }

            for (; i < length; i++)
            {
                if (Unsafe.AddByteOffset(ref source, i) == separator)
                    break;
            }
        }

    ret:
        return i;
    ret_add_mask_tzc:
        return i + uint.TrailingZeroCount(mask);
    }

    [MethodImpl(AggressiveInlining)]
    private static T LeadingZeroByteCount<T>(T x) where T : struct, IBinaryInteger<T> =>
        (BitConverter.IsLittleEndian ? T.TrailingZeroCount(x) : T.LeadingZeroCount(x)) >>> 3;

    [MethodImpl(AggressiveInlining)]
    private static T BitXor<T>(ref byte left, ref byte right, nuint offset) where T : struct, IBitwiseOperators<T, T, T> =>
        Unsafe.As<byte, T>(ref Unsafe.AddByteOffset(ref left, offset)) ^
        Unsafe.As<byte, T>(ref Unsafe.AddByteOffset(ref right, offset));
}