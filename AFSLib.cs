using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AFSLib
{
    public class AfsArchive
    {
        public List<AFSLib.Structs.File> Files { get; set; }

        public AfsArchive(List<AFSLib.Structs.File> files)
        {
            Files = files ?? new List<AFSLib.Structs.File>();
        }

        public AfsArchive()
        {
            Files = new List<AFSLib.Structs.File>();
        }

        public static bool TryFromFile(byte[] data, out AfsArchive archive)
        {
            archive = new AfsArchive();
            if (data == null || data.Length < 8)
                return false;

            string tag = Encoding.ASCII.GetString(data, 0, 3);
            if (!tag.Equals("AFS", StringComparison.OrdinalIgnoreCase))
                return false;

            int numFiles = BitConverter.ToInt32(data, 4);
            if (numFiles < 0 || numFiles > 100000)
                return false;

            int pos = 8;
            if (data.Length < pos + 8 * numFiles)
                return false;

            var entries = new (int offset, int length)[numFiles];
            for (int i = 0; i < numFiles; i++)
            {
                entries[i] = (BitConverter.ToInt32(data, pos), BitConverter.ToInt32(data, pos + 4));
                pos += 8;
            }

            int metaOffset = 0;
            int metaLength = 0;
            if (pos + 8 <= data.Length)
            {
                metaOffset = BitConverter.ToInt32(data, pos);
                metaLength = BitConverter.ToInt32(data, pos + 4);
            }

            AFSLib.AfsStructs.AfsFileMetadata[]? metas = null;
            if (metaOffset > 0 && metaOffset + 48 * numFiles <= data.Length)
            {
                metas = new AFSLib.AfsStructs.AfsFileMetadata[numFiles];
                for (int i = 0; i < numFiles; i++)
                {
                    metas[i] = ReadMetadata(data, metaOffset + i * 48);
                }
            }

            var files = new List<AFSLib.Structs.File>();
            for (int i = 0; i < numFiles; i++)
            {
                var e = entries[i];
                if (e.offset < 0 || e.length < 0 || e.offset + e.length > data.Length)
                    return false;

                var fileData = new byte[e.length];
                Buffer.BlockCopy(data, e.offset, fileData, 0, e.length);

                string name = i.ToString();
                DateTime? time = null;
                if (metas != null)
                {
                    name = metas[i].FileName;
                    if (string.IsNullOrEmpty(name))
                        name = i.ToString();
                    if (metas[i].HasTimeStamp)
                    {
                        try
                        {
                            time = new DateTime(metas[i].Year, metas[i].Month, metas[i].Day,
                                metas[i].Hour, metas[i].Minute, metas[i].Second);
                        }
                        catch
                        {
                            time = null;
                        }
                    }
                }

                var file = new AFSLib.Structs.File(name, fileData);
                if (time.HasValue)
                    file.ArchiveTime = time;
                files.Add(file);
            }

            archive = new AfsArchive(files);
            return true;
        }

        private static AFSLib.AfsStructs.AfsFileMetadata ReadMetadata(byte[] data, int offset)
        {
            var m = new AFSLib.AfsStructs.AfsFileMetadata();
            // 32-byte filename
            int len = 0;
            while (len < 32 && data[offset + len] != 0)
                len++;
            m.FileNameBytes = new byte[len];
            Buffer.BlockCopy(data, offset, m.FileNameBytes, 0, len);
            int o = offset + 32;
            m.Year = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Month = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Day = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Hour = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Minute = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Second = (ushort)BitConverter.ToUInt16(data, o); o += 2;
            m.Length = BitConverter.ToInt32(data, o);
            return m;
        }

        public byte[] ToBytes(int alignment = 2048, AFSLib.Enums.FileCreationMode creationMode = AFSLib.Enums.FileCreationMode.CreateWithMetadata)
        {
            int numFiles = Files.Count;
            bool withMeta = creationMode == AFSLib.Enums.FileCreationMode.CreateWithMetadata;
            int totalEntries = numFiles + (withMeta ? 1 : 0);

            int headerSize = RoundUp(8 + 8 * totalEntries, alignment);
            int fileSize = Files.Sum(f => RoundUp(f.Data.Length, alignment));
            int metadataSize = withMeta ? RoundUp(48 * numFiles, alignment) : 0;

            var entryOffsets = new int[numFiles];
            var entryLengths = new int[numFiles];
            int currentOffset = headerSize;
            for (int i = 0; i < numFiles; i++)
            {
                entryOffsets[i] = currentOffset;
                entryLengths[i] = Files[i].Data.Length;
                currentOffset = RoundUp(currentOffset + entryLengths[i], alignment);
            }
            int metadataOffset = currentOffset;

            using var ms = new MemoryStream();
            // header
            ms.Write(Encoding.ASCII.GetBytes("AFS"));
            ms.WriteByte(0);
            WriteInt(ms, numFiles);
            // file entries
            for (int i = 0; i < numFiles; i++)
            {
                WriteInt(ms, entryOffsets[i]);
                WriteInt(ms, entryLengths[i]);
            }
            // metadata entry
            if (withMeta)
            {
                WriteInt(ms, metadataOffset);
                WriteInt(ms, metadataSize);
            }
            // pad to headerSize
            while (ms.Length < headerSize)
                ms.WriteByte(0);

            // file data
            for (int i = 0; i < numFiles; i++)
            {
                ms.Write(Files[i].Data, 0, Files[i].Data.Length);
                Pad(ms, alignment);
            }

            // metadata
            if (withMeta)
            {
                long metaStart = ms.Length;
                for (int i = 0; i < numFiles; i++)
                {
                    WriteMetadata(ms, Files[i]);
                }
                // pad to metadataSize
                while (ms.Length - metaStart < metadataSize)
                    ms.WriteByte(0);
            }

            if (creationMode == AFSLib.Enums.FileCreationMode.CreateHeaderOnly)
            {
                // truncate to headerSize
                var arr = ms.ToArray();
                var res = new byte[headerSize];
                Buffer.BlockCopy(arr, 0, res, 0, headerSize);
                return res;
            }

            return ms.ToArray();
        }

        private static void WriteInt(Stream s, int v)
        {
            s.Write(BitConverter.GetBytes(v), 0, 4);
        }

        private static void Pad(Stream s, int alignment)
        {
            while (s.Length % alignment != 0)
                s.WriteByte(0);
        }

        private static void WriteMetadata(Stream s, AFSLib.Structs.File file)
        {
            var nameBytes = Encoding.ASCII.GetBytes(file.Name ?? "");
            var buf = new byte[32];
            int n = Math.Min(nameBytes.Length, 32);
            Buffer.BlockCopy(nameBytes, 0, buf, 0, n);
            s.Write(buf, 0, 32);

            var dt = file.ArchiveTime ?? DateTime.Now;
            WriteUShort(s, (ushort)dt.Year);
            WriteUShort(s, (ushort)dt.Month);
            WriteUShort(s, (ushort)dt.Day);
            WriteUShort(s, (ushort)dt.Hour);
            WriteUShort(s, (ushort)dt.Minute);
            WriteUShort(s, (ushort)dt.Second);
            WriteInt(s, file.Data.Length);
        }

        private static void WriteUShort(Stream s, ushort v)
        {
            s.Write(BitConverter.GetBytes(v), 0, 2);
        }

        private static int RoundUp(int number, int multiple)
        {
            if (multiple == 0)
                return number;
            int num = number % multiple;
            if (num == 0)
                return number;
            return number + multiple - num;
        }
    }
}

namespace AFSLib.Structs
{
    public class File
    {
        private string _name = "";

        public byte[] Data { get; set; }

        public DateTime? ArchiveTime { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (value != null && value.Length > 32)
                    throw new ArgumentException("Maximum Filename Length (including extension) is 32 bytes for AFS archive.");
                _name = value ?? "";
            }
        }

        public File(string name, byte[] data, DateTime archiveTime)
        {
            Name = name;
            Data = data;
            ArchiveTime = archiveTime;
        }

        public File(string name, byte[] data)
        {
            Name = name;
            Data = data;
            ArchiveTime = DateTime.Now;
        }

        public AFSLib.AfsStructs.AfsFileMetadata ToMetadata()
        {
            return new AFSLib.AfsStructs.AfsFileMetadata(Name, Data.Length, ArchiveTime);
        }
    }
}

namespace AFSLib.Enums
{
    public enum FileCreationMode
    {
        CreateWithMetadata,
        CreateNoMetadata,
        CreateHeaderOnly
    }
}

namespace AFSLib.AfsStructs
{
    public struct AfsFileEntry
    {
        public int Offset { get; set; }
        public int Length { get; set; }

        public AfsFileEntry(int offset, int length)
        {
            Offset = offset;
            Length = length;
        }
    }

    public class AfsFileMetadata
    {
        public byte[] FileNameBytes = Array.Empty<byte>();
        public ushort Year;
        public ushort Month;
        public ushort Day;
        public ushort Hour;
        public ushort Minute;
        public ushort Second;
        public int Length;

        public string FileName
        {
            get => Encoding.ASCII.GetString(FileNameBytes);
            set
            {
                var b = Encoding.ASCII.GetBytes(value ?? "");
                FileNameBytes = b.Length > 32 ? b[..32] : b;
            }
        }

        public bool HasTimeStamp
        {
            get
            {
                if (Year != 0 && Month != 0 && Day != 0 && Hour != 0 && Minute != 0)
                    return Second != 0;
                return false;
            }
        }

        public AfsFileMetadata() { }

        public AfsFileMetadata(string fileName, int length, DateTime? timeStamp)
        {
            Length = length;
            FileName = fileName;
            if (timeStamp.HasValue)
            {
                Year = (ushort)timeStamp.Value.Year;
                Month = (ushort)timeStamp.Value.Month;
                Day = (ushort)timeStamp.Value.Day;
                Hour = (ushort)timeStamp.Value.Hour;
                Minute = (ushort)timeStamp.Value.Minute;
                Second = (ushort)timeStamp.Value.Second;
            }
        }
    }

    public struct AfsHeader
    {
        // placeholder
    }
}

namespace AFSLib.Helpers
{
    internal class Mathematics
    {
        internal static int RoundUp(int number, int multiple)
        {
            if (multiple == 0) return number;
            int num = number % multiple;
            if (num == 0) return number;
            return number + multiple - num;
        }
    }
}
