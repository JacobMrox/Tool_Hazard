using System.Buffers.Binary;

namespace Tool_Hazard.Biohazard.RE0
{
    /// <summary>One background image inside an RE0 .mhp file.</summary>
    public sealed class MhpFrame
    {
        /// <summary>Zero-based frame number in file order.</summary>
        public int Index { get; init; }

        /// <summary>Offset of the JPEG in the source file.</summary>
        public int SourceOffset { get; init; }

        /// <summary>The extracted JPEG bytes.</summary>
        public required byte[] Data { get; init; }
    }

    /// <summary>
    /// Resident Evil Zero (GameCube / Wii) .mhp room backgrounds.
    ///
    /// All values are big-endian. Layout:
    ///   0x00  4  "MTHP" magic
    ///   0x04  4  total file size
    ///   0x08 ..  header fields (frame table offset/count, sizes)
    ///   0x20      chain of 32-byte "THP " frame descriptors; descriptor field 4
    ///             (offset 0x10) is the JPEG offset, field 6 (0x18) the aligned end
    ///             of the frame data
    ///   ...       the frames themselves, each a complete baseline JPEG
    ///
    /// Small files hold a single image, large ones up to 60 camera frames. Some
    /// frames are corrupt in the original data; those are salvaged up to the last
    /// EOI marker in the frame's allocation.
    /// </summary>
    public static class MhpFile
    {
        private const int DescriptorStart = 0x20;
        private const int DescriptorSize = 0x20;
        private const int MaxFrames = 512;
        private const byte MarkerPrefix = 0xFF;

        /// <summary>Extracts every JPEG frame from MHP data, in file order.</summary>
        public static IReadOnlyList<MhpFrame> ExtractFrames(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (data.Length < DescriptorStart + 4 ||
                data[0] != (byte)'M' || data[1] != (byte)'T' ||
                data[2] != (byte)'H' || data[3] != (byte)'P')
            {
                throw new InvalidDataException("Not an RE0 MHP file (missing MTHP magic).");
            }

            List<int> starts = ReadDescriptorStarts(data);
            if (starts.Count == 0)
                starts = ScanJpegStarts(data);
            if (starts.Count == 0)
                throw new InvalidDataException("No image frames were found in the MHP file.");

            var frames = new List<MhpFrame>(starts.Count);
            for (int i = 0; i < starts.Count; i++)
            {
                int start = starts[i];
                int limit = i + 1 < starts.Count ? starts[i + 1] : data.Length;

                // Prefer a clean marker walk; many MHP frames use a quirky
                // variant that only decoders tolerate, so fall back to the
                // last EOI marker inside the frame's allocation.
                if (!TryParseJpegEnd(data, start, limit, out int end))
                {
                    int eoi = LastIndexOfEoi(data, start, limit);
                    if (eoi < 0)
                        continue; // nothing usable in this frame
                    end = eoi + 2;
                }

                byte[] frame = new byte[end - start];
                Buffer.BlockCopy(data, start, frame, 0, frame.Length);
                frames.Add(new MhpFrame
                {
                    Index = frames.Count,
                    SourceOffset = start,
                    Data = frame
                });
            }

            if (frames.Count == 0)
                throw new InvalidDataException("No usable JPEG frames were found in the MHP file.");

            return frames;
        }

        /// <summary>Reads JPEG offsets from the chain of 32-byte "THP " descriptors.</summary>
        private static List<int> ReadDescriptorStarts(byte[] data)
        {
            var starts = new List<int>();
            int offset = DescriptorStart;
            while (offset + DescriptorSize <= data.Length && starts.Count < MaxFrames)
            {
                if (data[offset] != (byte)'T' || data[offset + 1] != (byte)'H' ||
                    data[offset + 2] != (byte)'P' || data[offset + 3] != (byte)' ')
                {
                    break;
                }

                int jpegOffset = (int)BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(offset + 0x10, 4));
                if (jpegOffset <= 0 || jpegOffset >= data.Length)
                    break;
                if (starts.Count > 0 && jpegOffset <= starts[^1])
                    break;

                starts.Add(jpegOffset);
                offset += DescriptorSize;
            }

            return starts;
        }

        /// <summary>Fallback: finds every SOI marker when the descriptor table is absent.</summary>
        private static List<int> ScanJpegStarts(byte[] data)
        {
            var starts = new List<int>();
            for (int i = 0; i + 3 <= data.Length && starts.Count < MaxFrames; i++)
            {
                if (data[i] == 0xFF && data[i + 1] == 0xD8 && data[i + 2] == 0xFF)
                {
                    starts.Add(i);
                    i += 2;
                }
            }

            return starts;
        }

        /// <summary>
        /// Walks the JPEG marker structure from <paramref name="start"/> and returns
        /// the position just past the EOI marker. Fails on corrupt data.
        /// </summary>
        private static bool TryParseJpegEnd(byte[] data, int start, int limit, out int end)
        {
            end = -1;
            if (start + 3 > limit || data[start] != 0xFF || data[start + 1] != 0xD8 || data[start + 2] != 0xFF)
                return false;

            int pos = start + 2;
            while (pos + 1 < limit)
            {
                if (data[pos] != MarkerPrefix)
                    return false;

                // Skip fill bytes (0xFF 0xFF ... before a marker).
                while (pos + 1 < limit && data[pos + 1] == MarkerPrefix)
                    pos++;

                byte marker = data[pos + 1];
                if (marker == 0xD9)
                {
                    end = pos + 2;
                    return true;
                }

                if (marker == 0xD8 || marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7))
                {
                    pos += 2;
                    continue;
                }

                if (pos + 4 > limit)
                    return false;
                int length = (data[pos + 2] << 8) | data[pos + 3];
                if (length < 2)
                    return false;
                pos += 2 + length;
                if (pos > limit)
                    return false;

                if (marker == 0xDA)
                {
                    // Entropy-coded data: 0xFF is byte-stuffed (0x00), a restart
                    // marker (0xD0..0xD7) or eventually the next real marker.
                    while (pos + 1 < limit)
                    {
                        if (data[pos] != MarkerPrefix)
                        {
                            pos++;
                            continue;
                        }

                        byte next = data[pos + 1];
                        if (next == 0x00 || (next >= 0xD0 && next <= 0xD7))
                        {
                            pos += 2;
                            continue;
                        }

                        if (next == MarkerPrefix)
                        {
                            pos++;
                            continue;
                        }

                        break;
                    }
                }
            }

            return false;
        }

        private static int LastIndexOfEoi(byte[] data, int start, int limit)
        {
            for (int i = Math.Min(limit, data.Length) - 2; i >= start; i--)
            {
                if (data[i] == 0xFF && data[i + 1] == 0xD9)
                    return i;
            }

            return -1;
        }
    }
}
