using System.Buffers.Binary;
using System.Text;

namespace Tool_Hazard.Biohazard.RE0
{
    /// <summary>A file stored inside an RE0 .arc archive.</summary>
    public sealed class Re0ArcEntry
    {
        public required string Name { get; init; }
        public string Extension { get; init; } = string.Empty;
        public uint Offset { get; init; }
        public uint Size { get; init; }

        /// <summary>The entry as a file name, for example "PL00.PLD".</summary>
        public string FileName => string.IsNullOrEmpty(Extension) ? Name : $"{Name}.{Extension}";
    }

    /// <summary>A file to store in a new RE0 .arc archive.</summary>
    public sealed class Re0ArcFile
    {
        public required string Name { get; init; }
        public string Extension { get; init; } = string.Empty;
        public required byte[] Data { get; init; }
    }

    /// <summary>
    /// Resident Evil Zero (GameCube / Wii) .arc archives.
    ///
    /// All values are big-endian.
    /// Header (32 bytes):
    ///   0x00  4  unknown (preserved when repacking an existing archive)
    ///   0x04  4  entry count
    ///   0x08  4  TOC offset
    /// TOC entry (32 bytes each):
    ///   0x00  4  data offset
    ///   0x04  4  data size
    ///   0x08  8  file name (ASCII, zero padded)
    ///   0x10 16  file extension (ASCII, zero padded)
    /// </summary>
    public static class Re0Arc
    {
        public const int HeaderSize = 32;
        public const int TocEntrySize = 32;

        /// <summary>Data alignment used when writing. The TOC offsets are authoritative for the game.</summary>
        public const int DataAlignment = 32;

        private const uint MaxEntryCount = 0x10000;

        /// <summary>Reads the header and table of contents of an archive.</summary>
        public static IReadOnlyList<Re0ArcEntry> Read(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            if (!stream.CanRead || !stream.CanSeek)
                throw new ArgumentException("The archive stream must be readable and seekable.", nameof(stream));

            Span<byte> header = stackalloc byte[HeaderSize];
            stream.ReadExactly(header);

            uint count = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(4));
            uint tocOffset = BinaryPrimitives.ReadUInt32BigEndian(header.Slice(8));
            if (count > MaxEntryCount)
                throw new InvalidDataException($"Implausible RE0 ARC entry count ({count}).");

            stream.Position = tocOffset;
            var toc = new byte[count * TocEntrySize];
            stream.ReadExactly(toc);

            var entries = new List<Re0ArcEntry>((int)count);
            for (int i = 0; i < count; i++)
            {
                ReadOnlySpan<byte> raw = toc.AsSpan(i * TocEntrySize, TocEntrySize);
                entries.Add(new Re0ArcEntry
                {
                    Offset = BinaryPrimitives.ReadUInt32BigEndian(raw),
                    Size = BinaryPrimitives.ReadUInt32BigEndian(raw.Slice(4)),
                    Name = DecodeName(raw.Slice(8, 8)),
                    Extension = DecodeName(raw.Slice(16, 16))
                });
            }

            return entries;
        }

        /// <summary>
        /// Extracts every entry to <paramref name="outputDirectory"/>. Returns the number of files written.
        /// When <paramref name="decompressAlz"/> is set, entries that parse as ALZ/LZ streams are
        /// stored decompressed (invalid streams are kept as-is).
        /// </summary>
        public static int ExtractAll(Stream stream, string outputDirectory, bool decompressAlz = false)
        {
            IReadOnlyList<Re0ArcEntry> entries = Read(stream);
            Directory.CreateDirectory(outputDirectory);

            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Re0ArcEntry entry in entries)
            {
                stream.Position = entry.Offset;
                var data = new byte[entry.Size];
                stream.ReadExactly(data);

                if (decompressAlz && AlzCodec.TryDecompress(data, out byte[] decompressed))
                    data = decompressed;

                string fileName = MakeUnique(SanitizeFileName(entry.FileName), usedNames);
                File.WriteAllBytes(Path.Combine(outputDirectory, fileName), data);
            }

            return entries.Count;
        }

        /// <summary>
        /// Writes a new archive. <paramref name="headerTemplate"/> optionally provides
        /// the unknown header bytes of an existing archive so a repack keeps them.
        /// </summary>
        public static void Write(
            Stream output,
            IReadOnlyList<Re0ArcFile> files,
            ReadOnlySpan<byte> headerTemplate = default)
        {
            ArgumentNullException.ThrowIfNull(output);
            ArgumentNullException.ThrowIfNull(files);
            if (!output.CanWrite)
                throw new ArgumentException("The output stream must be writable.", nameof(output));
            if (files.Count > MaxEntryCount)
                throw new ArgumentException($"Too many files for an RE0 ARC archive ({files.Count}).", nameof(files));

            var header = new byte[HeaderSize];
            headerTemplate.Slice(0, Math.Min(headerTemplate.Length, HeaderSize)).CopyTo(header);
            BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), (uint)files.Count);
            BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(8), HeaderSize);

            // Lay the data out first so the TOC can store the final offsets.
            long firstDataOffset = HeaderSize + (long)files.Count * TocEntrySize;
            var offsets = new long[files.Count];
            long cursor = firstDataOffset;
            for (int i = 0; i < files.Count; i++)
            {
                cursor = Align(cursor);
                offsets[i] = cursor;
                cursor += files[i].Data.Length;
            }

            output.Write(header);

            Span<byte> entry = stackalloc byte[TocEntrySize];
            for (int i = 0; i < files.Count; i++)
            {
                Re0ArcFile file = files[i];
                entry.Clear();
                BinaryPrimitives.WriteUInt32BigEndian(entry, checked((uint)offsets[i]));
                BinaryPrimitives.WriteUInt32BigEndian(entry.Slice(4), checked((uint)file.Data.Length));
                EncodeName(file.Name, entry.Slice(8, 8), "name");
                EncodeName(file.Extension, entry.Slice(16, 16), "extension");
                output.Write(entry);
            }

            var padding = new byte[DataAlignment];
            for (int i = 0; i < files.Count; i++)
            {
                long gap = offsets[i] - output.Position;
                while (gap > 0)
                {
                    int chunk = (int)Math.Min(gap, padding.Length);
                    output.Write(padding, 0, chunk);
                    gap -= chunk;
                }
                output.Write(files[i].Data);
            }
        }

        /// <summary>Builds archive entries from every file in a folder (flat, no subfolders).</summary>
        public static IReadOnlyList<Re0ArcFile> ReadDirectory(string directory)
        {
            var files = new List<Re0ArcFile>();
            foreach (string path in Directory.EnumerateFiles(directory)
                         .OrderBy(p => Path.GetFileName(p), StringComparer.OrdinalIgnoreCase))
            {
                string fileName = Path.GetFileName(path);
                int dot = fileName.IndexOf('.');
                files.Add(new Re0ArcFile
                {
                    Name = dot < 0 ? fileName : fileName[..dot],
                    Extension = dot < 0 ? string.Empty : fileName[(dot + 1)..],
                    Data = File.ReadAllBytes(path)
                });
            }
            return files;
        }

        private static long Align(long value)
            => (value + DataAlignment - 1) / DataAlignment * DataAlignment;

        private static string DecodeName(ReadOnlySpan<byte> raw)
        {
            int length = raw.IndexOf((byte)0);
            if (length < 0)
                length = raw.Length;
            return Encoding.ASCII.GetString(raw.Slice(0, length));
        }

        private static void EncodeName(string text, Span<byte> destination, string field)
        {
            text ??= string.Empty;
            int length = Encoding.ASCII.GetByteCount(text);
            if (length > destination.Length)
                throw new ArgumentException(
                    $"The {field} '{text}' is too long for an RE0 ARC entry (max {destination.Length} ASCII characters).");
            Encoding.ASCII.GetBytes(text, destination);
        }

        private static string SanitizeFileName(string fileName)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(invalid, '_');
            return fileName.Length == 0 ? "entry" : fileName;
        }

        private static string MakeUnique(string fileName, HashSet<string> used)
        {
            string candidate = fileName;
            string stem = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            int counter = 2;
            while (!used.Add(candidate))
                candidate = $"{stem}_{counter++}{extension}";
            return candidate;
        }
    }
}
