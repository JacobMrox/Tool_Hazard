using System.Buffers.Binary;

namespace Tool_Hazard.Biohazard.RE0
{
    /// <summary>
    /// ALZ/LZ ("alz"/"lz") compression used by Resident Evil Zero on
    /// GameCube and Wii.
    ///
    /// Layout (multi-byte values are little-endian):
    ///   0x00  u8   type: 0 = stored, 1 = 10-bit back-references,
    ///              2 = variable-width back-references
    ///   0x01  u32  decompressed size
    ///   0x05  ...  LSB-first bitstream
    ///
    /// Each token starts with one control bit: one value means literal
    /// (8 bits follow), the other means back-reference (distance, then
    /// length). Two control-bit conventions exist in the wild: the classic
    /// one (1 = back-reference) and the one used by RE0's message/text
    /// streams (0 = back-reference). Decompression tries both.
    ///
    /// A variable-length value is a unary width selector (zero bits until a 1)
    /// followed by 2, 4, 6 or 10 value bits. Type 1 stores the distance as a
    /// plain 10-bit value instead.
    /// </summary>
    public static class AlzCodec
    {
        public const int HeaderSize = 5;

        private static readonly int[] ValueWidths = { 2, 4, 6, 10 };

        private const int MaxDistance = 1024;
        private const int MaxMatchLength = 1023;
        private const int MaxChainCandidates = 200;

        /// <summary>Decompresses an ALZ/LZ stream.</summary>
        public static byte[] Decompress(ReadOnlySpan<byte> source) => Decompress(source, out _);

        /// <summary>
        /// Decompresses an ALZ/LZ stream and reports how many bits of the
        /// payload were left unread (padding at the end of the stream).
        /// </summary>
        public static byte[] Decompress(ReadOnlySpan<byte> source, out int trailingBits)
        {
            trailingBits = 0;
            if (source.Length < HeaderSize)
                throw new InvalidDataException("ALZ data is too short.");

            byte type = source[0];
            uint declaredSize = BinaryPrimitives.ReadUInt32LittleEndian(source.Slice(1, 4));
            if (type > 2)
                throw new InvalidDataException($"Unknown ALZ compression type {type}.");
            if (declaredSize > int.MaxValue)
                throw new InvalidDataException($"ALZ decompressed size is too large ({declaredSize}).");

            var output = new byte[declaredSize];
            ReadOnlySpan<byte> payload = source.Slice(HeaderSize);

            if (type == 0)
            {
                // Stored streams are exactly header + payload, with no slack.
                if (payload.Length != declaredSize)
                    throw new InvalidDataException("Stored ALZ data has an unexpected length.");
                payload.CopyTo(output);
                return output;
            }

            // Prefer the classic convention (1 = back-reference) and fall back to
            // the inverted one used by RE0's message/text streams.
            if (TryDecodePayload(payload, output, type, backReferenceBit: 1, out trailingBits))
                return output;
            if (TryDecodePayload(payload, output, type, backReferenceBit: 0, out trailingBits))
                return output;

            throw new InvalidDataException("ALZ data does not decode with either control-bit convention.");
        }

        /// <summary>
        /// Decodes the bitstream with one control-bit convention. Returns false
        /// when the stream is invalid or does not end within the last 32 bits.
        /// </summary>
        private static bool TryDecodePayload(
            ReadOnlySpan<byte> payload, byte[] output, byte type, int backReferenceBit, out int trailingBits)
        {
            trailingBits = 0;
            var reader = new BitReader(payload);
            int written = 0;
            try
            {
                while (written < output.Length)
                {
                    if (reader.ReadBit() == backReferenceBit)
                    {
                        int distance = (type == 1 ? reader.ReadBits(10) : ReadVariable(ref reader)) + 1;
                        int length = ReadVariable(ref reader);

                        if (length == 0 || distance > written)
                            return false;

                        // Overlapping copies are well defined and some streams
                        // rely on them, so copy byte by byte.
                        for (int i = 0; i < length && written < output.Length; i++)
                        {
                            output[written] = output[written - distance];
                            written++;
                        }
                    }
                    else
                    {
                        output[written++] = (byte)reader.ReadBits(8);
                    }
                }
            }
            catch (InvalidDataException)
            {
                return false;
            }

            // A real stream ends within the last few padding bits; anything
            // left over means this convention is wrong for the data.
            trailingBits = reader.RemainingBits;
            return trailingBits <= 32;
        }

        /// <summary>
        /// Tries to decompress a stream. Returns false when the data is not a
        /// valid ALZ stream. This is a heuristic used to detect compressed
        /// entries: an empty result is rejected, and a stream must be consumed
        /// almost to the end.
        /// </summary>
        public static bool TryDecompress(ReadOnlySpan<byte> source, out byte[] result)
        {
            if (source.Length <= HeaderSize ||
                source[0] > 2 ||
                BinaryPrimitives.ReadUInt32LittleEndian(source.Slice(1, 4)) == 0)
            {
                result = Array.Empty<byte>();
                return false;
            }

            try
            {
                result = Decompress(source);
                return true;
            }
            catch (InvalidDataException)
            {
                result = Array.Empty<byte>();
                return false;
            }
        }

        /// <summary>
        /// Compresses data into an ALZ stream.
        /// </summary>
        /// <param name="source">The data to compress.</param>
        /// <param name="type">0 = stored, 1 = 10-bit offsets, 2 = variable-width offsets.</param>
        /// <param name="backReferenceBit">
        /// Control bit that starts a back-reference: 0 for the convention used by
        /// RE0's own streams (the default), 1 for the classic convention.
        /// </param>
        public static byte[] Compress(ReadOnlySpan<byte> source, int type = 2, int backReferenceBit = 0)
        {
            if (type is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(type), type, "ALZ type must be 0, 1 or 2.");
            if (backReferenceBit is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(backReferenceBit), backReferenceBit,
                    "The control bit must be 0 or 1.");

            var output = new byte[HeaderSize + source.Length * 2 + 8];
            output[0] = (byte)type;
            BinaryPrimitives.WriteUInt32LittleEndian(output.AsSpan(1, 4), (uint)source.Length);

            if (type == 0)
            {
                source.CopyTo(output.AsSpan(HeaderSize));
                return output.AsSpan(0, HeaderSize + source.Length).ToArray();
            }

            var writer = new BitWriter(output.AsSpan(HeaderSize));

            // Hash chains over 2-byte keys: the shortest match the format
            // encodes is 2 bytes, so only equal prefixes can match.
            int[] heads = new int[1 << 16];
            heads.AsSpan().Fill(-1);
            int[] previous = new int[source.Length];

            void Insert(int position, ReadOnlySpan<byte> data, int[] heads, int[] previous)
            {
                if (position + 1 >= data.Length)
                    return;
                int key = data[position] | (data[position + 1] << 8);
                previous[position] = heads[key];
                heads[key] = position;
            }

            int index = 0;
            while (index < source.Length)
            {
                int bestLength = 0;
                int bestDistance = 0;

                if (index + 1 < source.Length)
                {
                    int key = source[index] | (source[index + 1] << 8);
                    int candidate = heads[key];
                    int maxLength = Math.Min(MaxMatchLength, source.Length - index);
                    int examined = 0;

                    while (candidate >= 0 && index - candidate <= MaxDistance && examined < MaxChainCandidates)
                    {
                        int distance = index - candidate;
                        int limit = Math.Min(maxLength, distance);
                        int length = 0;
                        while (length < limit && source[candidate + length] == source[index + length])
                            length++;

                        if (length > bestLength)
                        {
                            bestLength = length;
                            bestDistance = distance;
                            if (bestLength == maxLength)
                                break;
                        }

                        candidate = previous[candidate];
                        examined++;
                    }
                }

                if (bestLength >= 2)
                {
                    writer.WriteBit(backReferenceBit);
                    if (type == 1)
                        writer.WriteBits(10, bestDistance - 1);
                    else
                        WriteVariable(ref writer, bestDistance - 1);
                    WriteVariable(ref writer, bestLength);

                    for (int i = 0; i < bestLength; i++)
                        Insert(index + i, source, heads, previous);
                    index += bestLength;
                }
                else
                {
                    writer.WriteBit(1 - backReferenceBit);
                    writer.WriteBits(8, source[index]);
                    Insert(index, source, heads, previous);
                    index++;
                }
            }

            return output.AsSpan(0, HeaderSize + writer.ByteLength).ToArray();
        }

        private static int ReadVariable(ref BitReader reader)
        {
            int widthIndex = 0;
            while (reader.ReadBit() == 0)
            {
                widthIndex++;
                if (widthIndex >= ValueWidths.Length)
                    throw new InvalidDataException("Invalid ALZ variable-length code.");
            }
            return reader.ReadBits(ValueWidths[widthIndex]);
        }

        private static void WriteVariable(ref BitWriter writer, int value)
        {
            int widthIndex = 0;
            while ((value >> ValueWidths[widthIndex]) != 0)
            {
                widthIndex++;
                if (widthIndex >= ValueWidths.Length)
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Value is too large for the ALZ variable-length encoding.");
            }

            writer.WriteBits(ValueWidths[widthIndex] + 1 + widthIndex,
                (value << (1 + widthIndex)) | (1 << widthIndex));
        }

        private ref struct BitReader
        {
            private readonly ReadOnlySpan<byte> _data;
            private int _byteIndex;
            private int _bitIndex;

            public BitReader(ReadOnlySpan<byte> data)
            {
                _data = data;
                _byteIndex = 0;
                _bitIndex = 0;
            }

            public int ReadBit()
            {
                if (_byteIndex >= _data.Length)
                    throw new InvalidDataException("Unexpected end of ALZ bitstream.");

                int bit = (_data[_byteIndex] >> _bitIndex) & 1;
                if (++_bitIndex == 8)
                {
                    _bitIndex = 0;
                    _byteIndex++;
                }
                return bit;
            }

            public int ReadBits(int count)
            {
                int value = 0;
                for (int i = 0; i < count; i++)
                    value |= ReadBit() << i;
                return value;
            }

            /// <summary>Bits left in the stream, for end-of-stream validation.</summary>
            public int RemainingBits => (_data.Length - _byteIndex) * 8 - _bitIndex;
        }

        private ref struct BitWriter
        {
            private readonly Span<byte> _data;
            private int _byteIndex;
            private int _bitIndex;

            public BitWriter(Span<byte> data)
            {
                _data = data;
                _byteIndex = 0;
                _bitIndex = 0;
            }

            /// <summary>Number of bytes touched, including a partially written one.</summary>
            public int ByteLength => _byteIndex + (_bitIndex > 0 ? 1 : 0);

            public void WriteBit(int bit)
            {
                if (_byteIndex >= _data.Length)
                    throw new InvalidOperationException("ALZ output buffer overflow.");

                if (bit != 0)
                    _data[_byteIndex] |= (byte)(1 << _bitIndex);

                if (++_bitIndex == 8)
                {
                    _bitIndex = 0;
                    _byteIndex++;
                }
            }

            public void WriteBits(int count, int value)
            {
                for (int i = 0; i < count; i++)
                    WriteBit((value >> i) & 1);
            }
        }
    }
}
