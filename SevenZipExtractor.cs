using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace SevenZipExtractor;

public class ArchiveFile : IDisposable
{
	private SevenZipHandle sevenZipHandle;

	private readonly IInArchive archive;

	private readonly InStreamWrapper archiveStream;

	private IList<Entry> entries;

	private string libraryFilePath;

	public SevenZipFormat Format { get; private set; }

	public IList<Entry> Entries
	{
		get
		{
			if (entries != null)
			{
				return entries;
			}
			ulong maxCheckStartPosition = 32768uL;
			if (archive.Open(archiveStream, ref maxCheckStartPosition, null) != 0)
			{
				throw new SevenZipException("Unable to open archive");
			}
			uint numberOfItems = archive.GetNumberOfItems();
			entries = new List<Entry>();
			for (uint num = 0u; num < numberOfItems; num++)
			{
				string property = GetProperty<string>(num, ItemPropId.kpidPath);
				bool property2 = GetProperty<bool>(num, ItemPropId.kpidIsFolder);
				bool property3 = GetProperty<bool>(num, ItemPropId.kpidEncrypted);
				ulong property4 = GetProperty<ulong>(num, ItemPropId.kpidSize);
				ulong property5 = GetProperty<ulong>(num, ItemPropId.kpidPackedSize);
				DateTime propertySafe = GetPropertySafe<DateTime>(num, ItemPropId.kpidCreationTime);
				DateTime propertySafe2 = GetPropertySafe<DateTime>(num, ItemPropId.kpidLastWriteTime);
				DateTime propertySafe3 = GetPropertySafe<DateTime>(num, ItemPropId.kpidLastAccessTime);
				uint propertySafe4 = GetPropertySafe<uint>(num, ItemPropId.kpidCRC);
				uint propertySafe5 = GetPropertySafe<uint>(num, ItemPropId.kpidAttributes);
				string propertySafe6 = GetPropertySafe<string>(num, ItemPropId.kpidComment);
				string propertySafe7 = GetPropertySafe<string>(num, ItemPropId.kpidHostOS);
				string propertySafe8 = GetPropertySafe<string>(num, ItemPropId.kpidMethod);
				bool propertySafe9 = GetPropertySafe<bool>(num, ItemPropId.kpidSplitBefore);
				bool propertySafe10 = GetPropertySafe<bool>(num, ItemPropId.kpidSplitAfter);
				entries.Add(new Entry(archive, num)
				{
					FileName = property,
					IsFolder = property2,
					IsEncrypted = property3,
					Size = property4,
					PackedSize = property5,
					CreationTime = propertySafe,
					LastWriteTime = propertySafe2,
					LastAccessTime = propertySafe3,
					CRC = propertySafe4,
					Attributes = propertySafe5,
					Comment = propertySafe6,
					HostOS = propertySafe7,
					Method = propertySafe8,
					IsSplitBefore = propertySafe9,
					IsSplitAfter = propertySafe10
				});
			}
			return entries;
		}
	}

	public ArchiveFile(string archiveFilePath, string libraryFilePath = null)
	{
		this.libraryFilePath = libraryFilePath;
		InitializeAndValidateLibrary();
		if (!File.Exists(archiveFilePath))
		{
			throw new SevenZipException("Archive file not found");
		}
		string extension = Path.GetExtension(archiveFilePath);
		if (!GuessFormatFromExtension(extension, out var format) && !GuessFormatFromSignature(archiveFilePath, out format))
		{
			throw new SevenZipException(Path.GetFileName(archiveFilePath) + " is not a known archive type");
		}
		Format = format;
		archive = sevenZipHandle.CreateInArchive(Formats.FormatGuidMapping[format]);
		archiveStream = new InStreamWrapper(File.OpenRead(archiveFilePath));
	}

	public ArchiveFile(Stream archiveStream, SevenZipFormat? format = null, string libraryFilePath = null)
	{
		this.libraryFilePath = libraryFilePath;
		InitializeAndValidateLibrary();
		if (archiveStream == null)
		{
			throw new SevenZipException("archiveStream is null");
		}
		if (!format.HasValue)
		{
			if (!GuessFormatFromSignature(archiveStream, out var format2))
			{
				throw new SevenZipException("Unable to guess format automatically");
			}
			format = format2;
		}
		Format = format.Value;
		archive = sevenZipHandle.CreateInArchive(Formats.FormatGuidMapping[format.Value]);
		this.archiveStream = new InStreamWrapper(archiveStream);
	}

	public void Extract(string outputFolder, bool overwrite = false, string password = null)
	{
		Extract((Entry entry) =>
		{
			string text = Path.Combine(outputFolder, entry.FileName);
			if (entry.IsFolder)
			{
				return text;
			}
			return (!File.Exists(text) | overwrite) ? text : null;
		}, password);
	}

	public void Extract(Func<Entry, string> getOutputPath, string password = null)
	{
		IList<Stream> list = new List<Stream>();
		try
		{
			foreach (Entry entry in Entries)
			{
				string text = getOutputPath(entry);
				if (text == null)
				{
					list.Add(null);
					continue;
				}
				if (entry.IsFolder)
				{
					Directory.CreateDirectory(text);
					list.Add(null);
					continue;
				}
				string directoryName = Path.GetDirectoryName(text);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				list.Add(File.Create(text));
			}
			archive.Extract(null, uint.MaxValue, 0, new ArchiveStreamsCallback(list, password));
		}
		finally
		{
			foreach (Stream item in list)
			{
				item?.Dispose();
			}
		}
	}

	private T GetPropertySafe<T>(uint fileIndex, ItemPropId name)
	{
		try
		{
			return GetProperty<T>(fileIndex, name);
		}
		catch (InvalidCastException)
		{
			return default;
		}
	}

	private T GetProperty<T>(uint fileIndex, ItemPropId name)
	{
		PropVariant value = default;
		archive.GetProperty(fileIndex, name, ref value);
		object obj = value.GetObject();
		if (value.VarType == VarEnum.VT_EMPTY)
		{
			value.Clear();
			return default;
		}
		value.Clear();
		if (obj == null)
		{
			return default;
		}
		Type typeFromHandle = typeof(T);
		Type type = ((typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(Nullable<>)) ? Nullable.GetUnderlyingType(typeFromHandle) : typeFromHandle);
		if (type == typeof(DateTime))
		{
			return (T)(object)(DateTime)obj;
		}
		return (T)Convert.ChangeType(obj.ToString(), type);
	}

	private void InitializeAndValidateLibrary()
	{
		if (string.IsNullOrWhiteSpace(libraryFilePath))
		{
			string text = ((IntPtr.Size == 4) ? "x86" : "x64");
			if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z-" + text + ".dll")))
			{
				libraryFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z-" + text + ".dll");
			}
			else if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "7z-" + text + ".dll")))
			{
				libraryFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "7z-" + text + ".dll");
			}
			else if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", text, "7z.dll")))
			{
				libraryFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", text, "7z.dll");
			}
			else if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text, "7z.dll")))
			{
				libraryFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text, "7z.dll");
			}
			else if (File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "7-Zip", "7z.dll")))
			{
				libraryFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "7-Zip", "7z.dll");
			}
		}
		if (string.IsNullOrWhiteSpace(libraryFilePath))
		{
			throw new SevenZipException("libraryFilePath not set");
		}
		if (!File.Exists(libraryFilePath))
		{
			throw new SevenZipException("7z.dll not found");
		}
		try
		{
			sevenZipHandle = new SevenZipHandle(libraryFilePath);
		}
		catch (Exception innerException)
		{
			throw new SevenZipException("Unable to initialize SevenZipHandle", innerException);
		}
	}

	private bool GuessFormatFromExtension(string fileExtension, out SevenZipFormat format)
	{
		if (string.IsNullOrWhiteSpace(fileExtension))
		{
			format = SevenZipFormat.Undefined;
			return false;
		}
		fileExtension = fileExtension.TrimStart(new char[1] { '.' }).Trim().ToLowerInvariant();
		if (fileExtension.Equals("rar"))
		{
			format = SevenZipFormat.Undefined;
			return false;
		}
		if (!Formats.ExtensionFormatMapping.ContainsKey(fileExtension))
		{
			format = SevenZipFormat.Undefined;
			return false;
		}
		format = Formats.ExtensionFormatMapping[fileExtension];
		return true;
	}

	private bool GuessFormatFromSignature(string filePath, out SevenZipFormat format)
	{
		using FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		return GuessFormatFromSignature(stream, out format);
	}

	private bool GuessFormatFromSignature(Stream stream, out SevenZipFormat format)
	{
		int num = Formats.FileSignatures.Values.OrderByDescending((byte[] v) => v.Length).First().Length;
		byte[] array = new byte[num];
		int num2 = stream.Read(array, 0, num);
		stream.Position -= num2;
		if (num2 != num)
		{
			format = SevenZipFormat.Undefined;
			return false;
		}
		foreach (KeyValuePair<SevenZipFormat, byte[]> fileSignature in Formats.FileSignatures)
		{
			if (array.Take(fileSignature.Value.Length).SequenceEqual(fileSignature.Value))
			{
				format = fileSignature.Key;
				return true;
			}
		}
		format = SevenZipFormat.Undefined;
		return false;
	}

	~ArchiveFile()
	{
		Dispose(disposing: false);
	}

	protected void Dispose(bool disposing)
	{
		if (archiveStream != null)
		{
			archiveStream.Dispose();
		}
		if (archive != null)
		{
			Marshal.ReleaseComObject(archive);
		}
		if (sevenZipHandle != null)
		{
			sevenZipHandle.Dispose();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
internal class ArchiveFileCallback : IArchiveExtractCallback
{
	private readonly string fileName;

	private readonly uint fileNumber;

	private OutStreamWrapper fileStream;

	public ArchiveFileCallback(uint fileNumber, string fileName)
	{
		this.fileNumber = fileNumber;
		this.fileName = fileName;
	}

	public void SetTotal(ulong total)
	{
	}

	public void SetCompleted(ref ulong completeValue)
	{
	}

	public int GetStream(uint index, out ISequentialOutStream outStream, AskMode askExtractMode)
	{
		if (index != fileNumber || askExtractMode != AskMode.kExtract)
		{
			outStream = null;
			return 0;
		}
		string directoryName = Path.GetDirectoryName(fileName);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		fileStream = new OutStreamWrapper(File.Create(fileName));
		outStream = fileStream;
		return 0;
	}

	public void PrepareOperation(AskMode askExtractMode)
	{
	}

	public void SetOperationResult(OperationResult resultEOperationResult)
	{
		fileStream.Dispose();
	}
}
internal class ArchiveStreamCallback : IArchiveExtractCallback, ICryptoGetTextPassword
{
	private readonly uint fileNumber;

	private readonly Stream stream;

	public string Password { get; }

	public ArchiveStreamCallback(uint fileNumber, Stream stream, string password = null)
	{
		this.fileNumber = fileNumber;
		this.stream = stream;
		Password = password ?? "";
	}

	public void SetTotal(ulong total)
	{
	}

	public void SetCompleted(ref ulong completeValue)
	{
	}

	public int CryptoGetTextPassword(out string password)
	{
		password = Password;
		return 0;
	}

	public int GetStream(uint index, out ISequentialOutStream outStream, AskMode askExtractMode)
	{
		if (index != fileNumber || askExtractMode != AskMode.kExtract)
		{
			outStream = null;
			return 0;
		}
		outStream = new OutStreamWrapper(stream);
		return 0;
	}

	public void PrepareOperation(AskMode askExtractMode)
	{
	}

	public void SetOperationResult(OperationResult resultEOperationResult)
	{
	}
}
internal class ArchiveStreamsCallback : IArchiveExtractCallback, ICryptoGetTextPassword
{
	private readonly IList<Stream> streams;

	public string Password { get; }

	public ArchiveStreamsCallback(IList<Stream> streams, string password = null)
	{
		this.streams = streams;
		Password = password;
	}

	public int CryptoGetTextPassword(out string password)
	{
		password = Password;
		return 0;
	}

	public void SetTotal(ulong total)
	{
	}

	public void SetCompleted(ref ulong completeValue)
	{
	}

	public int GetStream(uint index, out ISequentialOutStream outStream, AskMode askExtractMode)
	{
		if (askExtractMode != AskMode.kExtract)
		{
			outStream = null;
			return 0;
		}
		if (streams == null)
		{
			outStream = null;
			return 0;
		}
		Stream stream = streams[(int)index];
		if (stream == null)
		{
			outStream = null;
			return 0;
		}
		outStream = new OutStreamWrapper(stream);
		return 0;
	}

	public void PrepareOperation(AskMode askExtractMode)
	{
	}

	public void SetOperationResult(OperationResult resultEOperationResult)
	{
	}
}
public class Entry
{
	private readonly IInArchive archive;

	private readonly uint index;

	public string FileName { get; internal set; }

	public bool IsFolder { get; internal set; }

	public ulong Size { get; internal set; }

	public ulong PackedSize { get; internal set; }

	public DateTime CreationTime { get; internal set; }

	public DateTime LastWriteTime { get; internal set; }

	public DateTime LastAccessTime { get; internal set; }

	public uint CRC { get; internal set; }

	public uint Attributes { get; internal set; }

	public bool IsEncrypted { get; internal set; }

	public string Comment { get; internal set; }

	public string Method { get; internal set; }

	public string HostOS { get; internal set; }

	public bool IsSplitBefore { get; set; }

	public bool IsSplitAfter { get; set; }

	internal Entry(IInArchive archive, uint index)
	{
		this.archive = archive;
		this.index = index;
	}

	public void Extract(string fileName, bool preserveTimestamp = true)
	{
		if (IsFolder)
		{
			Directory.CreateDirectory(fileName);
			return;
		}
		string directoryName = Path.GetDirectoryName(fileName);
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using (FileStream stream = File.Create(fileName))
		{
			Extract(stream);
		}
		if (preserveTimestamp)
		{
			File.SetLastWriteTime(fileName, LastWriteTime);
		}
	}

	public void Extract(Stream stream, string password = null)
	{
		archive.Extract(new uint[1] { index }, 1u, 0, new ArchiveStreamCallback(index, stream, password));
	}
}
public class Formats
{
	internal static readonly Dictionary<string, SevenZipFormat> ExtensionFormatMapping = new Dictionary<string, SevenZipFormat>
	{
		{
			"7z",
			SevenZipFormat.SevenZip
		},
		{
			"gz",
			SevenZipFormat.GZip
		},
		{
			"tar",
			SevenZipFormat.Tar
		},
		{
			"rar",
			SevenZipFormat.Rar
		},
		{
			"zip",
			SevenZipFormat.Zip
		},
		{
			"lzma",
			SevenZipFormat.Lzma
		},
		{
			"lzh",
			SevenZipFormat.Lzh
		},
		{
			"arj",
			SevenZipFormat.Arj
		},
		{
			"bz2",
			SevenZipFormat.BZip2
		},
		{
			"cab",
			SevenZipFormat.Cab
		},
		{
			"chm",
			SevenZipFormat.Chm
		},
		{
			"deb",
			SevenZipFormat.Deb
		},
		{
			"iso",
			SevenZipFormat.Iso
		},
		{
			"rpm",
			SevenZipFormat.Rpm
		},
		{
			"wim",
			SevenZipFormat.Wim
		},
		{
			"udf",
			SevenZipFormat.Udf
		},
		{
			"mub",
			SevenZipFormat.Mub
		},
		{
			"xar",
			SevenZipFormat.Xar
		},
		{
			"hfs",
			SevenZipFormat.Hfs
		},
		{
			"dmg",
			SevenZipFormat.Dmg
		},
		{
			"z",
			SevenZipFormat.Lzw
		},
		{
			"xz",
			SevenZipFormat.XZ
		},
		{
			"flv",
			SevenZipFormat.Flv
		},
		{
			"swf",
			SevenZipFormat.Swf
		},
		{
			"exe",
			SevenZipFormat.PE
		},
		{
			"dll",
			SevenZipFormat.PE
		},
		{
			"vhd",
			SevenZipFormat.Vhd
		}
	};

	internal static Dictionary<SevenZipFormat, Guid> FormatGuidMapping = new Dictionary<SevenZipFormat, Guid>
	{
		{
			SevenZipFormat.SevenZip,
			new Guid("23170f69-40c1-278a-1000-000110070000")
		},
		{
			SevenZipFormat.Arj,
			new Guid("23170f69-40c1-278a-1000-000110040000")
		},
		{
			SevenZipFormat.BZip2,
			new Guid("23170f69-40c1-278a-1000-000110020000")
		},
		{
			SevenZipFormat.Cab,
			new Guid("23170f69-40c1-278a-1000-000110080000")
		},
		{
			SevenZipFormat.Chm,
			new Guid("23170f69-40c1-278a-1000-000110e90000")
		},
		{
			SevenZipFormat.Compound,
			new Guid("23170f69-40c1-278a-1000-000110e50000")
		},
		{
			SevenZipFormat.Cpio,
			new Guid("23170f69-40c1-278a-1000-000110ed0000")
		},
		{
			SevenZipFormat.Deb,
			new Guid("23170f69-40c1-278a-1000-000110ec0000")
		},
		{
			SevenZipFormat.GZip,
			new Guid("23170f69-40c1-278a-1000-000110ef0000")
		},
		{
			SevenZipFormat.Iso,
			new Guid("23170f69-40c1-278a-1000-000110e70000")
		},
		{
			SevenZipFormat.Lzh,
			new Guid("23170f69-40c1-278a-1000-000110060000")
		},
		{
			SevenZipFormat.Lzma,
			new Guid("23170f69-40c1-278a-1000-0001100a0000")
		},
		{
			SevenZipFormat.Nsis,
			new Guid("23170f69-40c1-278a-1000-000110090000")
		},
		{
			SevenZipFormat.Rar,
			new Guid("23170f69-40c1-278a-1000-000110030000")
		},
		{
			SevenZipFormat.Rar5,
			new Guid("23170f69-40c1-278a-1000-000110CC0000")
		},
		{
			SevenZipFormat.Rpm,
			new Guid("23170f69-40c1-278a-1000-000110eb0000")
		},
		{
			SevenZipFormat.Split,
			new Guid("23170f69-40c1-278a-1000-000110ea0000")
		},
		{
			SevenZipFormat.Tar,
			new Guid("23170f69-40c1-278a-1000-000110ee0000")
		},
		{
			SevenZipFormat.Wim,
			new Guid("23170f69-40c1-278a-1000-000110e60000")
		},
		{
			SevenZipFormat.Lzw,
			new Guid("23170f69-40c1-278a-1000-000110050000")
		},
		{
			SevenZipFormat.Zip,
			new Guid("23170f69-40c1-278a-1000-000110010000")
		},
		{
			SevenZipFormat.Udf,
			new Guid("23170f69-40c1-278a-1000-000110E00000")
		},
		{
			SevenZipFormat.Xar,
			new Guid("23170f69-40c1-278a-1000-000110E10000")
		},
		{
			SevenZipFormat.Mub,
			new Guid("23170f69-40c1-278a-1000-000110E20000")
		},
		{
			SevenZipFormat.Hfs,
			new Guid("23170f69-40c1-278a-1000-000110E30000")
		},
		{
			SevenZipFormat.Dmg,
			new Guid("23170f69-40c1-278a-1000-000110E40000")
		},
		{
			SevenZipFormat.XZ,
			new Guid("23170f69-40c1-278a-1000-0001100C0000")
		},
		{
			SevenZipFormat.Mslz,
			new Guid("23170f69-40c1-278a-1000-000110D50000")
		},
		{
			SevenZipFormat.PE,
			new Guid("23170f69-40c1-278a-1000-000110DD0000")
		},
		{
			SevenZipFormat.Elf,
			new Guid("23170f69-40c1-278a-1000-000110DE0000")
		},
		{
			SevenZipFormat.Swf,
			new Guid("23170f69-40c1-278a-1000-000110D70000")
		},
		{
			SevenZipFormat.Vhd,
			new Guid("23170f69-40c1-278a-1000-000110DC0000")
		},
		{
			SevenZipFormat.Flv,
			new Guid("23170f69-40c1-278a-1000-000110D60000")
		},
		{
			SevenZipFormat.SquashFS,
			new Guid("23170f69-40c1-278a-1000-000110D20000")
		},
		{
			SevenZipFormat.Lzma86,
			new Guid("23170f69-40c1-278a-1000-0001100B0000")
		},
		{
			SevenZipFormat.Ppmd,
			new Guid("23170f69-40c1-278a-1000-0001100D0000")
		},
		{
			SevenZipFormat.TE,
			new Guid("23170f69-40c1-278a-1000-000110CF0000")
		},
		{
			SevenZipFormat.UEFIc,
			new Guid("23170f69-40c1-278a-1000-000110D00000")
		},
		{
			SevenZipFormat.UEFIs,
			new Guid("23170f69-40c1-278a-1000-000110D10000")
		},
		{
			SevenZipFormat.CramFS,
			new Guid("23170f69-40c1-278a-1000-000110D30000")
		},
		{
			SevenZipFormat.APM,
			new Guid("23170f69-40c1-278a-1000-000110D40000")
		},
		{
			SevenZipFormat.Swfc,
			new Guid("23170f69-40c1-278a-1000-000110D80000")
		},
		{
			SevenZipFormat.Ntfs,
			new Guid("23170f69-40c1-278a-1000-000110D90000")
		},
		{
			SevenZipFormat.Fat,
			new Guid("23170f69-40c1-278a-1000-000110DA0000")
		},
		{
			SevenZipFormat.Mbr,
			new Guid("23170f69-40c1-278a-1000-000110DB0000")
		},
		{
			SevenZipFormat.MachO,
			new Guid("23170f69-40c1-278a-1000-000110DF0000")
		}
	};

	internal static Dictionary<SevenZipFormat, byte[]> FileSignatures = new Dictionary<SevenZipFormat, byte[]>
	{
		{
			SevenZipFormat.Rar5,
			new byte[8] { 82, 97, 114, 33, 26, 7, 1, 0 }
		},
		{
			SevenZipFormat.Rar,
			new byte[7] { 82, 97, 114, 33, 26, 7, 0 }
		},
		{
			SevenZipFormat.Vhd,
			new byte[8] { 99, 111, 110, 101, 99, 116, 105, 120 }
		},
		{
			SevenZipFormat.Deb,
			new byte[7] { 33, 60, 97, 114, 99, 104, 62 }
		},
		{
			SevenZipFormat.Dmg,
			new byte[7] { 120, 1, 115, 13, 98, 98, 96 }
		},
		{
			SevenZipFormat.SevenZip,
			new byte[6] { 55, 122, 188, 175, 39, 28 }
		},
		{
			SevenZipFormat.Tar,
			new byte[5] { 117, 115, 116, 97, 114 }
		},
		{
			SevenZipFormat.Iso,
			new byte[5] { 67, 68, 48, 48, 49 }
		},
		{
			SevenZipFormat.Cab,
			new byte[4] { 77, 83, 67, 70 }
		},
		{
			SevenZipFormat.Rpm,
			new byte[4] { 237, 171, 238, 219 }
		},
		{
			SevenZipFormat.Xar,
			new byte[4] { 120, 97, 114, 33 }
		},
		{
			SevenZipFormat.Chm,
			new byte[4] { 73, 84, 83, 70 }
		},
		{
			SevenZipFormat.BZip2,
			new byte[3] { 66, 90, 104 }
		},
		{
			SevenZipFormat.Flv,
			new byte[3] { 70, 76, 86 }
		},
		{
			SevenZipFormat.Swf,
			new byte[3] { 70, 87, 83 }
		},
		{
			SevenZipFormat.GZip,
			new byte[2] { 31, 11 }
		},
		{
			SevenZipFormat.Zip,
			new byte[2] { 80, 75 }
		},
		{
			SevenZipFormat.Arj,
			new byte[2] { 96, 234 }
		},
		{
			SevenZipFormat.Lzh,
			new byte[3] { 45, 108, 104 }
		},
		{
			SevenZipFormat.SquashFS,
			new byte[4] { 104, 115, 113, 115 }
		}
	};
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000600200000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IArchiveExtractCallback
{
	void SetTotal(ulong total);

	void SetCompleted([In] ref ulong completeValue);

	[PreserveSig]
	int GetStream(uint index, [MarshalAs(UnmanagedType.Interface)] out ISequentialOutStream outStream, AskMode askExtractMode);

	void PrepareOperation(AskMode askExtractMode);

	void SetOperationResult(OperationResult resultEOperationResult);
}
internal static class Kernel32Dll
{
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern SafeLibraryHandle LoadLibrary([MarshalAs(UnmanagedType.LPTStr)] string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	internal static extern IntPtr GetProcAddress(SafeLibraryHandle hModule, [MarshalAs(UnmanagedType.LPStr)] string procName);

	[DllImport("kernel32.dll")]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool FreeLibrary(IntPtr hModule);
}
internal sealed class SafeLibraryHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	public SafeLibraryHandle()
		: base(ownsHandle: true)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	protected override bool ReleaseHandle()
	{
		return Kernel32Dll.FreeLibrary(handle);
	}
}
public class SevenZipException : Exception
{
	public SevenZipException()
	{
	}

	public SevenZipException(string message)
		: base(message)
	{
	}

	public SevenZipException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SevenZipException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
public enum SevenZipFormat
{
	Undefined,
	SevenZip,
	Arj,
	BZip2,
	Cab,
	Chm,
	Compound,
	Cpio,
	Deb,
	GZip,
	Iso,
	Lzh,
	Lzma,
	Nsis,
	Rar,
	Rar5,
	Rpm,
	Split,
	Tar,
	Wim,
	Lzw,
	Zip,
	Udf,
	Xar,
	Mub,
	Hfs,
	Dmg,
	XZ,
	Mslz,
	Flv,
	Swf,
	PE,
	Elf,
	Msi,
	Vhd,
	SquashFS,
	Lzma86,
	Ppmd,
	TE,
	UEFIc,
	UEFIs,
	CramFS,
	APM,
	Swfc,
	Ntfs,
	Fat,
	Mbr,
	MachO
}
internal class SevenZipHandle : IDisposable
{
	private SafeLibraryHandle sevenZipSafeHandle;

	public SevenZipHandle(string sevenZipLibPath)
	{
		sevenZipSafeHandle = Kernel32Dll.LoadLibrary(sevenZipLibPath);
		if (sevenZipSafeHandle.IsInvalid)
		{
			throw new Win32Exception();
		}
		if (Kernel32Dll.GetProcAddress(sevenZipSafeHandle, "GetHandlerProperty") == IntPtr.Zero)
		{
			sevenZipSafeHandle.Close();
			throw new ArgumentException();
		}
	}

	~SevenZipHandle()
	{
		Dispose(disposing: false);
	}

	protected void Dispose(bool disposing)
	{
		if (sevenZipSafeHandle != null && !sevenZipSafeHandle.IsClosed)
		{
			sevenZipSafeHandle.Close();
		}
		sevenZipSafeHandle = null;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public IInArchive CreateInArchive(Guid classId)
	{
		if (sevenZipSafeHandle == null)
		{
			throw new ObjectDisposedException("SevenZipHandle");
		}
		CreateObjectDelegate createObjectDelegate = (CreateObjectDelegate)Marshal.GetDelegateForFunctionPointer(Kernel32Dll.GetProcAddress(sevenZipSafeHandle, "CreateObject"), typeof(CreateObjectDelegate));
		Guid interfaceID = typeof(IInArchive).GUID;
		createObjectDelegate(ref classId, ref interfaceID, out var outObject);
		return outObject as IInArchive;
	}
}
internal struct PropArray
{
	private uint length;

	private IntPtr pointerValues;
}
[StructLayout(LayoutKind.Explicit)]
internal struct PropVariant
{
	[FieldOffset(0)]
	public ushort vt;

	[FieldOffset(8)]
	public IntPtr pointerValue;

	[FieldOffset(8)]
	public byte byteValue;

	[FieldOffset(8)]
	public long longValue;

	[FieldOffset(8)]
	public FILETIME filetime;

	[FieldOffset(8)]
	public PropArray propArray;

	public VarEnum VarType => (VarEnum)vt;

	[DllImport("ole32.dll")]
	private static extern int PropVariantClear(ref PropVariant pvar);

	public void Clear()
	{
		switch (VarType)
		{
		case VarEnum.VT_NULL:
		case VarEnum.VT_I2:
		case VarEnum.VT_I4:
		case VarEnum.VT_R4:
		case VarEnum.VT_R8:
		case VarEnum.VT_CY:
		case VarEnum.VT_DATE:
		case VarEnum.VT_ERROR:
		case VarEnum.VT_BOOL:
		case VarEnum.VT_I1:
		case VarEnum.VT_UI1:
		case VarEnum.VT_UI2:
		case VarEnum.VT_UI4:
		case VarEnum.VT_I8:
		case VarEnum.VT_UI8:
		case VarEnum.VT_INT:
		case VarEnum.VT_UINT:
		case VarEnum.VT_HRESULT:
		case VarEnum.VT_FILETIME:
			vt = 0;
			break;
		default:
			PropVariantClear(ref this);
			break;
		case VarEnum.VT_EMPTY:
			break;
		}
	}

	public object GetObject()
	{
		switch (VarType)
		{
		case VarEnum.VT_EMPTY:
			return null;
		case VarEnum.VT_FILETIME:
			return DateTime.FromFileTime(longValue);
		default:
		{
			GCHandle gCHandle = GCHandle.Alloc(this, GCHandleType.Pinned);
			try
			{
				return Marshal.GetObjectForNativeVariant(gCHandle.AddrOfPinnedObject());
			}
			finally
			{
				gCHandle.Free();
			}
		}
		}
	}
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000000050000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IProgress
{
	void SetTotal(ulong total);

	void SetCompleted([In] ref ulong completeValue);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000600100000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IArchiveOpenCallback
{
	void SetTotal(IntPtr files, IntPtr bytes);

	void SetCompleted(IntPtr files, IntPtr bytes);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000500100000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ICryptoGetTextPassword
{
	[PreserveSig]
	int CryptoGetTextPassword([MarshalAs(UnmanagedType.BStr)] out string password);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000500110000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ICryptoGetTextPassword2
{
	[PreserveSig]
	int CryptoGetTextPassword2(ref int passwordIsDefined, [MarshalAs(UnmanagedType.BStr)] out string password);
}
internal enum AskMode
{
	kExtract,
	kTest,
	kSkip
}
internal enum OperationResult
{
	kOK,
	kUnSupportedMethod,
	kDataError,
	kCRCError
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000600300000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IArchiveOpenVolumeCallback
{
	void GetProperty(ItemPropId propID, IntPtr value);

	[PreserveSig]
	int GetStream([MarshalAs(UnmanagedType.LPWStr)] string name, [MarshalAs(UnmanagedType.Interface)] out IInStream inStream);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000600400000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IInArchiveGetStream
{
	[return: MarshalAs(UnmanagedType.Interface)]
	ISequentialInStream GetStream(uint index);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000300010000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISequentialInStream
{
	uint Read([Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] data, uint size);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000300020000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISequentialOutStream
{
	[PreserveSig]
	int Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] data, uint size, IntPtr processedSize);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000300030000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IInStream
{
	uint Read([Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] data, uint size);

	void Seek(long offset, uint seekOrigin, IntPtr newPosition);
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000300040000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IOutStream
{
	[PreserveSig]
	int Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] data, uint size, IntPtr processedSize);

	void Seek(long offset, uint seekOrigin, IntPtr newPosition);

	[PreserveSig]
	int SetSize(long newSize);
}
internal enum ItemPropId : uint
{
	kpidNoProperty = 0u,
	kpidHandlerItemIndex = 2u,
	kpidPath = 3u,
	kpidName = 4u,
	kpidExtension = 5u,
	kpidIsFolder = 6u,
	kpidSize = 7u,
	kpidPackedSize = 8u,
	kpidAttributes = 9u,
	kpidCreationTime = 10u,
	kpidLastAccessTime = 11u,
	kpidLastWriteTime = 12u,
	kpidSolid = 13u,
	kpidCommented = 14u,
	kpidEncrypted = 15u,
	kpidSplitBefore = 16u,
	kpidSplitAfter = 17u,
	kpidDictionarySize = 18u,
	kpidCRC = 19u,
	kpidType = 20u,
	kpidIsAnti = 21u,
	kpidMethod = 22u,
	kpidHostOS = 23u,
	kpidFileSystem = 24u,
	kpidUser = 25u,
	kpidGroup = 26u,
	kpidBlock = 27u,
	kpidComment = 28u,
	kpidPosition = 29u,
	kpidPrefix = 30u,
	kpidTotalSize = 4352u,
	kpidFreeSpace = 4353u,
	kpidClusterSize = 4354u,
	kpidVolumeName = 4355u,
	kpidLocalName = 4608u,
	kpidProvider = 4609u,
	kpidUserDefined = 65536u
}
[ComImport]
[Guid("23170F69-40C1-278A-0000-000600600000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IInArchive
{
	[PreserveSig]
	int Open(IInStream stream, [In] ref ulong maxCheckStartPosition, [MarshalAs(UnmanagedType.Interface)] IArchiveOpenCallback openArchiveCallback);

	void Close();

	uint GetNumberOfItems();

	void GetProperty(uint index, ItemPropId propID, ref PropVariant value);

	[PreserveSig]
	int Extract([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] uint[] indices, uint numItems, int testMode, [MarshalAs(UnmanagedType.Interface)] IArchiveExtractCallback extractCallback);

	void GetArchiveProperty(uint propID, ref PropVariant value);

	uint GetNumberOfProperties();

	void GetPropertyInfo(uint index, [MarshalAs(UnmanagedType.BStr)] out string name, out ItemPropId propID, out ushort varType);

	uint GetNumberOfArchiveProperties();

	void GetArchivePropertyInfo(uint index, [MarshalAs(UnmanagedType.BStr)] string name, ref uint propID, ref ushort varType);
}
internal enum ArchivePropId : uint
{
	kName,
	kClassID,
	kExtension,
	kAddExtension,
	kUpdate,
	kKeepName,
	kStartSignature,
	kFinishSignature,
	kAssociate
}
[UnmanagedFunctionPointer(CallingConvention.StdCall)]
internal delegate int CreateObjectDelegate([In] ref Guid classID, [In] ref Guid interfaceID, [MarshalAs(UnmanagedType.Interface)] out object outObject);
[UnmanagedFunctionPointer(CallingConvention.StdCall)]
internal delegate int GetHandlerPropertyDelegate(ArchivePropId propID, ref PropVariant value);
[UnmanagedFunctionPointer(CallingConvention.StdCall)]
internal delegate int GetNumberOfFormatsDelegate(out uint numFormats);
[UnmanagedFunctionPointer(CallingConvention.StdCall)]
internal delegate int GetHandlerProperty2Delegate(uint formatIndex, ArchivePropId propID, ref PropVariant value);
internal class StreamWrapper : IDisposable
{
	protected Stream BaseStream;

	protected StreamWrapper(Stream baseStream)
	{
		BaseStream = baseStream;
	}

	public void Dispose()
	{
		BaseStream.Close();
	}

	public virtual void Seek(long offset, uint seekOrigin, IntPtr newPosition)
	{
		long val = BaseStream.Seek(offset, (SeekOrigin)seekOrigin);
		if (newPosition != IntPtr.Zero)
		{
			Marshal.WriteInt64(newPosition, val);
		}
	}
}
internal class InStreamWrapper : StreamWrapper, ISequentialInStream, IInStream
{
	public InStreamWrapper(Stream baseStream)
		: base(baseStream)
	{
	}

	public uint Read(byte[] data, uint size)
	{
		return (uint)BaseStream.Read(data, 0, (int)size);
	}
}
internal class OutStreamWrapper : StreamWrapper, ISequentialOutStream, IOutStream
{
	public OutStreamWrapper(Stream baseStream)
		: base(baseStream)
	{
	}

	public int SetSize(long newSize)
	{
		BaseStream.SetLength(newSize);
		return 0;
	}

	public int Write(byte[] data, uint size, IntPtr processedSize)
	{
		BaseStream.Write(data, 0, (int)size);
		if (processedSize != IntPtr.Zero)
		{
			Marshal.WriteInt32(processedSize, (int)size);
		}
		return 0;
	}
}
