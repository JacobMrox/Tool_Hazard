using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using NVorbis.Contracts;
using NVorbis.Contracts.Ogg;
using NVorbis.Ogg;

namespace NVorbis
{
	internal class Codebook : ICodebook
	{
		private class FastRange : IReadOnlyList<int>, IEnumerable<int>, IEnumerable, IReadOnlyCollection<int>
		{
			[ThreadStatic]
			private static FastRange _cachedRange;

			private int _start;

			private int _count;

			public int this[int index]
			{
				get
				{
					if (index > _count)
					{
						throw new ArgumentOutOfRangeException();
					}
					return _start + index;
				}
			}

			public int Count => _count;

			internal static FastRange Get(int start, int count)
			{
				FastRange fastRange = _cachedRange ?? (_cachedRange = new FastRange());
				fastRange._start = start;
				fastRange._count = count;
				return fastRange;
			}

			private FastRange()
			{
			}

			public IEnumerator<int> GetEnumerator()
			{
				throw new NotSupportedException();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}

		private int[] _lengths;

		private float[] _lookupTable;

		private IReadOnlyList<HuffmanListNode> _overflowList;

		private IReadOnlyList<HuffmanListNode> _prefixList;

		private int _prefixBitLength;

		private int _maxBits;

		public float this[int entry, int dim] => _lookupTable[entry * Dimensions + dim];

		public int Dimensions { get; private set; }

		public int Entries { get; private set; }

		public int MapType { get; private set; }

		public void Init(IPacket packet, IHuffman huffman)
		{
			if (packet.ReadBits(24) != 5653314)
			{
				throw new InvalidDataException("Book header had invalid signature!");
			}
			Dimensions = (int)packet.ReadBits(16);
			Entries = (int)packet.ReadBits(24);
			_lengths = new int[Entries];
			InitTree(packet, huffman);
			InitLookupTable(packet);
		}

		private void InitTree(IPacket packet, IHuffman huffman)
		{
			int num = 0;
			bool flag;
			int num5;
			if (packet.ReadBit())
			{
				int num2 = (int)packet.ReadBits(5) + 1;
				int num3 = 0;
				while (num3 < Entries)
				{
					int num4 = (int)packet.ReadBits(Utils.ilog(Entries - num3));
					while (--num4 >= 0)
					{
						_lengths[num3++] = num2;
					}
					num2++;
				}
				num = 0;
				flag = false;
				num5 = num2;
			}
			else
			{
				num5 = -1;
				flag = packet.ReadBit();
				for (int i = 0; i < Entries; i++)
				{
					if (!flag || packet.ReadBit())
					{
						_lengths[i] = (int)packet.ReadBits(5) + 1;
						num++;
					}
					else
					{
						_lengths[i] = -1;
					}
					if (_lengths[i] > num5)
					{
						num5 = _lengths[i];
					}
				}
			}
			if ((_maxBits = num5) > -1)
			{
				int[] array = null;
				if (flag && num >= Entries >> 2)
				{
					array = new int[Entries];
					Array.Copy(_lengths, array, Entries);
					flag = false;
				}
				int num6 = (flag ? num : 0);
				int[] array2 = null;
				int[] array3 = null;
				if (!flag)
				{
					array3 = new int[Entries];
				}
				else if (num6 != 0)
				{
					array = new int[num6];
					array3 = new int[num6];
					array2 = new int[num6];
				}
				if (!ComputeCodewords(flag, array3, array, _lengths, Entries, array2))
				{
					throw new InvalidDataException();
				}
				IReadOnlyList<int> readOnlyList = array2;
				IReadOnlyList<int> value = readOnlyList ?? FastRange.Get(0, array3.Length);
				huffman.GenerateTable(value, array ?? _lengths, array3);
				_prefixList = huffman.PrefixTree;
				_prefixBitLength = huffman.TableBits;
				_overflowList = huffman.OverflowList;
			}
		}

		private bool ComputeCodewords(bool sparse, int[] codewords, int[] codewordLengths, int[] len, int n, int[] values)
		{
			int num = 0;
			uint[] array = new uint[32];
			int i;
			for (i = 0; i < n && len[i] <= 0; i++)
			{
			}
			if (i == n)
			{
				return true;
			}
			AddEntry(sparse, codewords, codewordLengths, 0u, i, num++, len[i], values);
			for (int j = 1; j <= len[i]; j++)
			{
				array[j] = (uint)(1 << 32 - j);
			}
			for (int j = i + 1; j < n; j++)
			{
				int num2 = len[j];
				if (num2 <= 0)
				{
					continue;
				}
				while (num2 > 0 && array[num2] == 0)
				{
					num2--;
				}
				if (num2 == 0)
				{
					return false;
				}
				uint num3 = array[num2];
				array[num2] = 0u;
				AddEntry(sparse, codewords, codewordLengths, Utils.BitReverse(num3), j, num++, len[j], values);
				if (num2 != len[j])
				{
					for (int num4 = len[j]; num4 > num2; num4--)
					{
						array[num4] = num3 + (uint)(1 << 32 - num4);
					}
				}
			}
			return true;
		}

		private void AddEntry(bool sparse, int[] codewords, int[] codewordLengths, uint huffCode, int symbol, int count, int len, int[] values)
		{
			if (sparse)
			{
				codewords[count] = (int)huffCode;
				codewordLengths[count] = len;
				values[count] = symbol;
			}
			else
			{
				codewords[symbol] = (int)huffCode;
			}
		}

		private void InitLookupTable(IPacket packet)
		{
			MapType = (int)packet.ReadBits(4);
			if (MapType == 0)
			{
				return;
			}
			float num = Utils.ConvertFromVorbisFloat32((uint)packet.ReadBits(32));
			float num2 = Utils.ConvertFromVorbisFloat32((uint)packet.ReadBits(32));
			int count = (int)packet.ReadBits(4) + 1;
			bool flag = packet.ReadBit();
			int num3 = Entries * Dimensions;
			float[] array = new float[num3];
			if (MapType == 1)
			{
				num3 = lookup1_values();
			}
			uint[] array2 = new uint[num3];
			for (int i = 0; i < num3; i++)
			{
				array2[i] = (uint)packet.ReadBits(count);
			}
			if (MapType == 1)
			{
				for (int j = 0; j < Entries; j++)
				{
					double num4 = 0.0;
					int num5 = 1;
					for (int k = 0; k < Dimensions; k++)
					{
						int num6 = j / num5 % num3;
						double num7 = (double)((float)array2[num6] * num2 + num) + num4;
						array[j * Dimensions + k] = (float)num7;
						if (flag)
						{
							num4 = num7;
						}
						num5 *= num3;
					}
				}
			}
			else
			{
				for (int l = 0; l < Entries; l++)
				{
					double num8 = 0.0;
					int num9 = l * Dimensions;
					for (int m = 0; m < Dimensions; m++)
					{
						double num10 = (double)((float)array2[num9] * num2 + num) + num8;
						array[l * Dimensions + m] = (float)num10;
						if (flag)
						{
							num8 = num10;
						}
						num9++;
					}
				}
			}
			_lookupTable = array;
		}

		private int lookup1_values()
		{
			int num = (int)Math.Floor(Math.Exp(Math.Log(Entries) / (double)Dimensions));
			if (Math.Floor(Math.Pow(num + 1, Dimensions)) <= (double)Entries)
			{
				num++;
			}
			return num;
		}

		public int DecodeScalar(IPacket packet)
		{
			int index = (int)packet.TryPeekBits(_prefixBitLength, out var bitsRead);
			if (bitsRead == 0)
			{
				return -1;
			}
			HuffmanListNode huffmanListNode = _prefixList[index];
			if (huffmanListNode != null)
			{
				packet.SkipBits(huffmanListNode.Length);
				return huffmanListNode.Value;
			}
			index = (int)packet.TryPeekBits(_maxBits, out var _);
			for (int i = 0; i < _overflowList.Count; i++)
			{
				huffmanListNode = _overflowList[i];
				if (huffmanListNode.Bits == (index & huffmanListNode.Mask))
				{
					packet.SkipBits(huffmanListNode.Length);
					return huffmanListNode.Value;
				}
			}
			return -1;
		}
	}
	/// <summary>
	/// Provides a concrete base implementation of <see cref="T:NVorbis.Contracts.IPacket" />.
	/// </summary>
	public abstract class DataPacket : IPacket
	{
		/// <summary>
		/// Defines flags to apply to the current packet
		/// </summary>
		[Flags]
		protected enum PacketFlags : byte
		{
			/// <summary>
			/// Packet is first since reader had to resync with stream.
			/// </summary>
			IsResync = 1,
			/// <summary>
			/// Packet is the last in the logical stream.
			/// </summary>
			IsEndOfStream = 2,
			/// <summary>
			/// Packet does not have all its data available.
			/// </summary>
			IsShort = 4,
			/// <summary>
			/// Flag for use by inheritors.
			/// </summary>
			User0 = 8,
			/// <summary>
			/// Flag for use by inheritors.
			/// </summary>
			User1 = 0x10,
			/// <summary>
			/// Flag for use by inheritors.
			/// </summary>
			User2 = 0x20,
			/// <summary>
			/// Flag for use by inheritors.
			/// </summary>
			User3 = 0x40,
			/// <summary>
			/// Flag for use by inheritors.
			/// </summary>
			User4 = 0x80
		}

		private ulong _bitBucket;

		private int _bitCount;

		private byte _overflowBits;

		private PacketFlags _packetFlags;

		private int _readBits;

		/// <summary>
		/// Gets the number of container overhead bits associated with this packet.
		/// </summary>
		public int ContainerOverheadBits { get; set; }

		/// <summary>
		/// Gets the granule position of the packet, if known.
		/// </summary>
		public long? GranulePosition { get; set; }

		/// <summary>
		/// Gets whether this packet occurs immediately following a loss of sync in the stream.
		/// </summary>
		public bool IsResync
		{
			get
			{
				return GetFlag(PacketFlags.IsResync);
			}
			set
			{
				SetFlag(PacketFlags.IsResync, value);
			}
		}

		/// <summary>
		/// Gets whether this packet did not read its full data.
		/// </summary>
		public bool IsShort
		{
			get
			{
				return GetFlag(PacketFlags.IsShort);
			}
			private set
			{
				SetFlag(PacketFlags.IsShort, value);
			}
		}

		/// <summary>
		/// Gets whether the packet is the last packet of the stream.
		/// </summary>
		public bool IsEndOfStream
		{
			get
			{
				return GetFlag(PacketFlags.IsEndOfStream);
			}
			set
			{
				SetFlag(PacketFlags.IsEndOfStream, value);
			}
		}

		/// <summary>
		/// Gets the number of bits read from the packet.
		/// </summary>
		public int BitsRead => _readBits;

		/// <summary>
		/// Gets the number of bits left in the packet.
		/// </summary>
		public int BitsRemaining => TotalBits - _readBits;

		/// <summary>
		/// Gets the total number of bits in the packet.
		/// </summary>
		protected abstract int TotalBits { get; }

		private bool GetFlag(PacketFlags flag)
		{
			return _packetFlags.HasFlag(flag);
		}

		private void SetFlag(PacketFlags flag, bool value)
		{
			if (value)
			{
				_packetFlags |= flag;
			}
			else
			{
				_packetFlags &= (PacketFlags)(byte)(~(int)flag);
			}
		}

		/// <summary>
		/// Reads the next byte in the packet.
		/// </summary>
		/// <returns>The next byte in the packet, or <c>-1</c> if no more data is available.</returns>
		protected abstract int ReadNextByte();

		/// <summary>
		/// Frees the buffers and caching for the packet instance.
		/// </summary>
		public virtual void Done()
		{
		}

		/// <summary>
		/// Resets the read buffers to the beginning of the packet.
		/// </summary>
		public virtual void Reset()
		{
			_bitBucket = 0uL;
			_bitCount = 0;
			_overflowBits = 0;
			_readBits = 0;
		}

		ulong IPacket.ReadBits(int count)
		{
			if (count == 0)
			{
				return 0uL;
			}
			ulong result = TryPeekBits(count, out var _);
			SkipBits(count);
			return result;
		}

		/// <summary>
		/// Attempts to read the specified number of bits from the packet.  Does not advance the read position.
		/// </summary>
		/// <param name="count">The number of bits to read.</param>
		/// <param name="bitsRead">Outputs the actual number of bits read.</param>
		/// <returns>The value of the bits read.</returns>
		public ulong TryPeekBits(int count, out int bitsRead)
		{
			switch (count)
			{
			default:
				throw new ArgumentOutOfRangeException("count");
			case 0:
				bitsRead = 0;
				return 0uL;
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
				break;
			}
			while (_bitCount < count)
			{
				int num = ReadNextByte();
				if (num == -1)
				{
					bitsRead = _bitCount;
					return _bitBucket;
				}
				_bitBucket = (ulong)((long)(num & 0xFF) << _bitCount) | _bitBucket;
				_bitCount += 8;
				if (_bitCount > 64)
				{
					_overflowBits = (byte)(num >> 72 - _bitCount);
				}
			}
			ulong num2 = _bitBucket;
			if (count < 64)
			{
				num2 &= (ulong)((1L << count) - 1);
			}
			bitsRead = count;
			return num2;
		}

		/// <summary>
		/// Advances the read position by the the specified number of bits.
		/// </summary>
		/// <param name="count">The number of bits to skip reading.</param>
		public void SkipBits(int count)
		{
			if (count <= 0)
			{
				return;
			}
			if (_bitCount > count)
			{
				if (count > 63)
				{
					_bitBucket = 0uL;
				}
				else
				{
					_bitBucket >>= count;
				}
				if (_bitCount > 64)
				{
					int num = _bitCount - 64;
					_bitBucket |= (ulong)_overflowBits << _bitCount - count - num;
					if (num > count)
					{
						_overflowBits = (byte)(_overflowBits >> count);
					}
				}
				_bitCount -= count;
				_readBits += count;
				return;
			}
			if (_bitCount == count)
			{
				_bitBucket = 0uL;
				_bitCount = 0;
				_readBits += count;
				return;
			}
			count -= _bitCount;
			_readBits += _bitCount;
			_bitCount = 0;
			_bitBucket = 0uL;
			while (count > 8)
			{
				if (ReadNextByte() == -1)
				{
					count = 0;
					IsShort = true;
					break;
				}
				count -= 8;
				_readBits += 8;
			}
			if (count > 0)
			{
				int num2 = ReadNextByte();
				if (num2 == -1)
				{
					IsShort = true;
					return;
				}
				_bitBucket = (ulong)(num2 >> count);
				_bitCount = 8 - count;
				_readBits += count;
			}
		}
	}
	/// <summary>
	/// Provides extension methods for NVorbis types.
	/// </summary>
	public static class Extensions
	{
		/// <summary>
		/// Reads into the specified buffer.
		/// </summary>
		/// <param name="packet">The packet instance to use.</param>
		/// <param name="buffer">The buffer to read into.</param>
		/// <param name="index">The index into the buffer to use.</param>
		/// <param name="count">The number of bytes to read into the buffer.</param>
		/// <returns>The number of bytes actually read into the buffer.</returns>
		public static int Read(this IPacket packet, byte[] buffer, int index, int count)
		{
			if (index < 0 || index >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			for (int i = 0; i < count; i++)
			{
				byte b = (byte)packet.TryPeekBits(8, out var bitsRead);
				if (bitsRead == 0)
				{
					return i;
				}
				buffer[index++] = b;
				packet.SkipBits(8);
			}
			return count;
		}

		/// <summary>
		/// Reads the specified number of bytes from the packet and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>A byte array holding the data read.</returns>
		public static byte[] ReadBytes(this IPacket packet, int count)
		{
			byte[] array = new byte[count];
			int num = packet.Read(array, 0, count);
			if (num < count)
			{
				byte[] array2 = new byte[num];
				Buffer.BlockCopy(array, 0, array2, 0, num);
				return array2;
			}
			return array;
		}

		/// <summary>
		/// Reads one bit from the packet and advances the read position.
		/// </summary>
		/// <returns><see langword="true" /> if the bit was a one, otehrwise <see langword="false" />.</returns>
		public static bool ReadBit(this IPacket packet)
		{
			return packet.ReadBits(1) == 1;
		}

		/// <summary>
		/// Reads the next byte from the packet. Does not advance the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The byte read from the packet.</returns>
		public static byte PeekByte(this IPacket packet)
		{
			int bitsRead;
			return (byte)packet.TryPeekBits(8, out bitsRead);
		}

		/// <summary>
		/// Reads the next byte from the packet and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The byte read from the packet.</returns>
		public static byte ReadByte(this IPacket packet)
		{
			return (byte)packet.ReadBits(8);
		}

		/// <summary>
		/// Reads the next 16 bits from the packet as a <see cref="T:System.Int16" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 16 bits.</returns>
		public static short ReadInt16(this IPacket packet)
		{
			return (short)packet.ReadBits(16);
		}

		/// <summary>
		/// Reads the next 32 bits from the packet as a <see cref="T:System.Int32" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 32 bits.</returns>
		public static int ReadInt32(this IPacket packet)
		{
			return (int)packet.ReadBits(32);
		}

		/// <summary>
		/// Reads the next 64 bits from the packet as a <see cref="T:System.Int64" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 64 bits.</returns>
		public static long ReadInt64(this IPacket packet)
		{
			return (long)packet.ReadBits(64);
		}

		/// <summary>
		/// Reads the next 16 bits from the packet as a <see cref="T:System.UInt16" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 16 bits.</returns>
		public static ushort ReadUInt16(this IPacket packet)
		{
			return (ushort)packet.ReadBits(16);
		}

		/// <summary>
		/// Reads the next 32 bits from the packet as a <see cref="T:System.UInt32" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 32 bits.</returns>
		public static uint ReadUInt32(this IPacket packet)
		{
			return (uint)packet.ReadBits(32);
		}

		/// <summary>
		/// Reads the next 64 bits from the packet as a <see cref="T:System.UInt64" /> and advances the position counter.
		/// </summary>
		/// <param name="packet"></param>
		/// <returns>The value of the next 64 bits.</returns>
		public static ulong ReadUInt64(this IPacket packet)
		{
			return packet.ReadBits(64);
		}

		/// <summary>
		/// Advances the position counter by the specified number of bytes.
		/// </summary>
		/// <param name="packet"></param>
		/// <param name="count">The number of bytes to advance.</param>
		public static void SkipBytes(this IPacket packet, int count)
		{
			packet.SkipBits(count * 8);
		}
	}
	internal class Factory : IFactory
	{
		public IHuffman CreateHuffman()
		{
			return new Huffman();
		}

		public IMdct CreateMdct()
		{
			return new Mdct();
		}

		public ICodebook CreateCodebook()
		{
			return new Codebook();
		}

		public IFloor CreateFloor(IPacket packet)
		{
			return (int)packet.ReadBits(16) switch
			{
				0 => (IFloor)new Floor0(), 
				1 => new Floor1(), 
				_ => throw new InvalidDataException("Invalid floor type!"), 
			};
		}

		public IMapping CreateMapping(IPacket packet)
		{
			if (packet.ReadBits(16) != 0L)
			{
				throw new InvalidDataException("Invalid mapping type!");
			}
			return new Mapping();
		}

		public IMode CreateMode()
		{
			return new Mode();
		}

		public IResidue CreateResidue(IPacket packet)
		{
			return (int)packet.ReadBits(16) switch
			{
				0 => (IResidue)new Residue0(), 
				1 => new Residue1(), 
				2 => new Residue2(), 
				_ => throw new InvalidDataException("Invalid residue type!"), 
			};
		}
	}
	internal class Floor0 : IFloor
	{
		private class Data : IFloorData
		{
			internal float[] Coeff;

			internal float Amp;

			public bool ExecuteChannel
			{
				get
				{
					if (ForceEnergy || Amp > 0f)
					{
						return !ForceNoEnergy;
					}
					return false;
				}
			}

			public bool ForceEnergy { get; set; }

			public bool ForceNoEnergy { get; set; }
		}

		private int _order;

		private int _rate;

		private int _bark_map_size;

		private int _ampBits;

		private int _ampOfs;

		private int _ampDiv;

		private ICodebook[] _books;

		private int _bookBits;

		private Dictionary<int, float[]> _wMap;

		private Dictionary<int, int[]> _barkMaps;

		public void Init(IPacket packet, int channels, int block0Size, int block1Size, ICodebook[] codebooks)
		{
			_order = (int)packet.ReadBits(8);
			_rate = (int)packet.ReadBits(16);
			_bark_map_size = (int)packet.ReadBits(16);
			_ampBits = (int)packet.ReadBits(6);
			_ampOfs = (int)packet.ReadBits(8);
			_books = new ICodebook[(int)packet.ReadBits(4) + 1];
			if (_order < 1 || _rate < 1 || _bark_map_size < 1 || _books.Length == 0)
			{
				throw new InvalidDataException();
			}
			_ampDiv = (1 << _ampBits) - 1;
			for (int i = 0; i < _books.Length; i++)
			{
				int num = (int)packet.ReadBits(8);
				if (num < 0 || num >= codebooks.Length)
				{
					throw new InvalidDataException();
				}
				ICodebook codebook = codebooks[num];
				if (codebook.MapType == 0 || codebook.Dimensions < 1)
				{
					throw new InvalidDataException();
				}
				_books[i] = codebook;
			}
			_bookBits = Utils.ilog(_books.Length);
			_barkMaps = new Dictionary<int, int[]>
			{
				[block0Size] = SynthesizeBarkCurve(block0Size / 2),
				[block1Size] = SynthesizeBarkCurve(block1Size / 2)
			};
			_wMap = new Dictionary<int, float[]>
			{
				[block0Size] = SynthesizeWDelMap(block0Size / 2),
				[block1Size] = SynthesizeWDelMap(block1Size / 2)
			};
		}

		private int[] SynthesizeBarkCurve(int n)
		{
			float num = (float)_bark_map_size / toBARK(_rate / 2);
			int[] array = new int[n + 1];
			for (int i = 0; i < n - 1; i++)
			{
				array[i] = Math.Min(_bark_map_size - 1, (int)Math.Floor(toBARK((float)_rate / 2f / (float)n * (float)i) * num));
			}
			array[n] = -1;
			return array;
		}

		private static float toBARK(double lsp)
		{
			return (float)(13.1 * Math.Atan(0.00074 * lsp) + 2.24 * Math.Atan(1.85E-08 * lsp * lsp) + 0.0001 * lsp);
		}

		private float[] SynthesizeWDelMap(int n)
		{
			float num = (float)(Math.PI / (double)_bark_map_size);
			float[] array = new float[n];
			for (int i = 0; i < n; i++)
			{
				array[i] = 2f * (float)Math.Cos(num * (float)i);
			}
			return array;
		}

		public IFloorData Unpack(IPacket packet, int blockSize, int channel)
		{
			Data data = new Data
			{
				Coeff = new float[_order + 1]
			};
			data.Amp = packet.ReadBits(_ampBits);
			if (data.Amp > 0f)
			{
				Array.Clear(data.Coeff, 0, data.Coeff.Length);
				data.Amp = data.Amp / (float)_ampDiv * (float)_ampOfs;
				uint num = (uint)packet.ReadBits(_bookBits);
				if (num >= _books.Length)
				{
					data.Amp = 0f;
					return data;
				}
				ICodebook codebook = _books[num];
				int i = 0;
				while (i < _order)
				{
					int num2 = codebook.DecodeScalar(packet);
					if (num2 == -1)
					{
						data.Amp = 0f;
						return data;
					}
					int num3 = 0;
					for (; i < _order; i++)
					{
						if (num3 >= codebook.Dimensions)
						{
							break;
						}
						data.Coeff[i] = codebook[num2, num3];
						num3++;
					}
				}
				float num4 = 0f;
				int num5 = 0;
				while (num5 < _order)
				{
					int num6 = 0;
					while (num5 < _order && num6 < codebook.Dimensions)
					{
						data.Coeff[num5] += num4;
						num5++;
						num6++;
					}
					num4 = data.Coeff[num5 - 1];
				}
			}
			return data;
		}

		public void Apply(IFloorData floorData, int blockSize, float[] residue)
		{
			if (!(floorData is Data data))
			{
				throw new ArgumentException("Incorrect packet data!");
			}
			int num = blockSize / 2;
			if (data.Amp > 0f)
			{
				int[] array = _barkMaps[blockSize];
				float[] array2 = _wMap[blockSize];
				int num2 = 0;
				for (num2 = 0; num2 < _order; num2++)
				{
					data.Coeff[num2] = 2f * (float)Math.Cos(data.Coeff[num2]);
				}
				num2 = 0;
				while (num2 < num)
				{
					int num3 = array[num2];
					float num4 = 0.5f;
					float num5 = 0.5f;
					float num6 = array2[num3];
					int i;
					for (i = 1; i < _order; i += 2)
					{
						num5 *= num6 - data.Coeff[i - 1];
						num4 *= num6 - data.Coeff[i];
					}
					if (i == _order)
					{
						num5 *= num6 - data.Coeff[i - 1];
						num4 *= num4 * (4f - num6 * num6);
						num5 *= num5;
					}
					else
					{
						num4 *= num4 * (2f - num6);
						num5 *= num5 * (2f + num6);
					}
					num5 = data.Amp / (float)Math.Sqrt(num4 + num5) - (float)_ampOfs;
					num5 = (float)Math.Exp(num5 * 0.11512925f);
					residue[num2] *= num5;
					while (array[++num2] == num3)
					{
						residue[num2] *= num5;
					}
				}
			}
			else
			{
				Array.Clear(residue, 0, num);
			}
		}
	}
	internal class Floor1 : IFloor
	{
		private class Data : IFloorData
		{
			internal int[] Posts = new int[64];

			internal int PostCount;

			public bool ExecuteChannel
			{
				get
				{
					if (ForceEnergy || PostCount > 0)
					{
						return !ForceNoEnergy;
					}
					return false;
				}
			}

			public bool ForceEnergy { get; set; }

			public bool ForceNoEnergy { get; set; }
		}

		private int[] _partitionClass;

		private int[] _classDimensions;

		private int[] _classSubclasses;

		private int[] _xList;

		private int[] _classMasterBookIndex;

		private int[] _hNeigh;

		private int[] _lNeigh;

		private int[] _sortIdx;

		private int _multiplier;

		private int _range;

		private int _yBits;

		private ICodebook[] _classMasterbooks;

		private ICodebook[][] _subclassBooks;

		private int[][] _subclassBookIndex;

		private static readonly int[] _rangeLookup = new int[4] { 256, 128, 86, 64 };

		private static readonly int[] _yBitsLookup = new int[4] { 8, 7, 7, 6 };

		private static readonly float[] inverse_dB_table = new float[256]
		{
			1.0649863E-07f, 1.1341951E-07f, 1.2079015E-07f, 1.2863978E-07f, 1.369995E-07f, 1.459025E-07f, 1.5538409E-07f, 1.6548181E-07f, 1.7623574E-07f, 1.8768856E-07f,
			1.998856E-07f, 2.128753E-07f, 2.2670913E-07f, 2.4144197E-07f, 2.5713223E-07f, 2.7384212E-07f, 2.9163792E-07f, 3.1059022E-07f, 3.307741E-07f, 3.5226967E-07f,
			3.7516213E-07f, 3.995423E-07f, 4.255068E-07f, 4.5315863E-07f, 4.8260745E-07f, 5.1397E-07f, 5.4737063E-07f, 5.829419E-07f, 6.208247E-07f, 6.611694E-07f,
			7.041359E-07f, 7.4989464E-07f, 7.98627E-07f, 8.505263E-07f, 9.057983E-07f, 9.646621E-07f, 1.0273513E-06f, 1.0941144E-06f, 1.1652161E-06f, 1.2409384E-06f,
			1.3215816E-06f, 1.4074654E-06f, 1.4989305E-06f, 1.5963394E-06f, 1.7000785E-06f, 1.8105592E-06f, 1.9282195E-06f, 2.053526E-06f, 2.1869757E-06f, 2.3290977E-06f,
			2.4804558E-06f, 2.6416496E-06f, 2.813319E-06f, 2.9961443E-06f, 3.1908505E-06f, 3.39821E-06f, 3.619045E-06f, 3.8542307E-06f, 4.1047006E-06f, 4.371447E-06f,
			4.6555283E-06f, 4.958071E-06f, 5.280274E-06f, 5.623416E-06f, 5.988857E-06f, 6.3780467E-06f, 6.7925284E-06f, 7.2339453E-06f, 7.704048E-06f, 8.2047E-06f,
			8.737888E-06f, 9.305725E-06f, 9.910464E-06f, 1.0554501E-05f, 1.1240392E-05f, 1.1970856E-05f, 1.2748789E-05f, 1.3577278E-05f, 1.4459606E-05f, 1.5399271E-05f,
			1.6400005E-05f, 1.7465769E-05f, 1.8600793E-05f, 1.9809577E-05f, 2.1096914E-05f, 2.2467912E-05f, 2.3928002E-05f, 2.5482977E-05f, 2.7139005E-05f, 2.890265E-05f,
			3.078091E-05f, 3.2781227E-05f, 3.4911533E-05f, 3.718028E-05f, 3.9596467E-05f, 4.2169668E-05f, 4.491009E-05f, 4.7828602E-05f, 5.0936775E-05f, 5.424693E-05f,
			5.7772202E-05f, 6.152657E-05f, 6.552491E-05f, 6.9783084E-05f, 7.4317984E-05f, 7.914758E-05f, 8.429104E-05f, 8.976875E-05f, 9.560242E-05f, 0.00010181521f,
			0.00010843174f, 0.00011547824f, 0.00012298267f, 0.00013097477f, 0.00013948625f, 0.00014855085f, 0.00015820454f, 0.00016848555f, 0.00017943469f, 0.00019109536f,
			0.00020351382f, 0.0002167393f, 0.00023082423f, 0.00024582449f, 0.00026179955f, 0.00027881275f, 0.00029693157f, 0.00031622787f, 0.00033677815f, 0.00035866388f,
			0.00038197188f, 0.00040679457f, 0.00043323037f, 0.0004613841f, 0.0004913675f, 0.00052329927f, 0.0005573062f, 0.0005935231f, 0.0006320936f, 0.0006731706f,
			0.000716917f, 0.0007635063f, 0.00081312325f, 0.00086596457f, 0.00092223985f, 0.0009821722f, 0.0010459992f, 0.0011139743f, 0.0011863665f, 0.0012634633f,
			0.0013455702f, 0.0014330129f, 0.0015261382f, 0.0016253153f, 0.0017309374f, 0.0018434235f, 0.0019632196f, 0.0020908006f, 0.0022266726f, 0.0023713743f,
			0.0025254795f, 0.0026895993f, 0.0028643848f, 0.0030505287f, 0.003248769f, 0.0034598925f, 0.0036847359f, 0.0039241905f, 0.0041792067f, 0.004450795f,
			0.004740033f, 0.005048067f, 0.0053761187f, 0.005725489f, 0.0060975635f, 0.0064938175f, 0.0069158226f, 0.0073652514f, 0.007843887f, 0.008353627f,
			0.008896492f, 0.009474637f, 0.010090352f, 0.01074608f, 0.011444421f, 0.012188144f, 0.012980198f, 0.013823725f, 0.014722068f, 0.015678791f,
			0.016697686f, 0.017782796f, 0.018938422f, 0.020169148f, 0.021479854f, 0.022875736f, 0.02436233f, 0.025945531f, 0.027631618f, 0.029427277f,
			0.031339627f, 0.03337625f, 0.035545226f, 0.037855156f, 0.0403152f, 0.042935107f, 0.045725275f, 0.048696756f, 0.05186135f, 0.05523159f,
			0.05882085f, 0.062643364f, 0.06671428f, 0.07104975f, 0.075666964f, 0.08058423f, 0.08582105f, 0.09139818f, 0.097337745f, 0.1036633f,
			0.11039993f, 0.11757434f, 0.12521498f, 0.13335215f, 0.14201812f, 0.15124726f, 0.16107617f, 0.1715438f, 0.18269168f, 0.19456401f,
			0.20720787f, 0.22067343f, 0.23501402f, 0.25028655f, 0.26655158f, 0.28387362f, 0.3023213f, 0.32196787f, 0.34289113f, 0.36517414f,
			0.3889052f, 0.41417846f, 0.44109413f, 0.4697589f, 0.50028646f, 0.53279793f, 0.5674221f, 0.6042964f, 0.64356697f, 0.6853896f,
			0.72993004f, 0.777365f, 0.8278826f, 0.88168305f, 0.9389798f, 1f
		};

		public void Init(IPacket packet, int channels, int block0Size, int block1Size, ICodebook[] codebooks)
		{
			int num = -1;
			_partitionClass = new int[(uint)packet.ReadBits(5)];
			for (int i = 0; i < _partitionClass.Length; i++)
			{
				_partitionClass[i] = (int)packet.ReadBits(4);
				if (_partitionClass[i] > num)
				{
					num = _partitionClass[i];
				}
			}
			_classDimensions = new int[++num];
			_classSubclasses = new int[num];
			_classMasterbooks = new ICodebook[num];
			_classMasterBookIndex = new int[num];
			_subclassBooks = new ICodebook[num][];
			_subclassBookIndex = new int[num][];
			for (int j = 0; j < num; j++)
			{
				_classDimensions[j] = (int)packet.ReadBits(3) + 1;
				_classSubclasses[j] = (int)packet.ReadBits(2);
				if (_classSubclasses[j] > 0)
				{
					_classMasterBookIndex[j] = (int)packet.ReadBits(8);
					_classMasterbooks[j] = codebooks[_classMasterBookIndex[j]];
				}
				_subclassBooks[j] = new ICodebook[1 << _classSubclasses[j]];
				_subclassBookIndex[j] = new int[_subclassBooks[j].Length];
				for (int k = 0; k < _subclassBooks[j].Length; k++)
				{
					int num2 = (int)packet.ReadBits(8) - 1;
					if (num2 >= 0)
					{
						_subclassBooks[j][k] = codebooks[num2];
					}
					_subclassBookIndex[j][k] = num2;
				}
			}
			_multiplier = (int)packet.ReadBits(2);
			_range = _rangeLookup[_multiplier];
			_yBits = _yBitsLookup[_multiplier];
			_multiplier++;
			int num3 = (int)packet.ReadBits(4);
			List<int> list = new List<int>();
			list.Add(0);
			list.Add(1 << num3);
			for (int l = 0; l < _partitionClass.Length; l++)
			{
				int num4 = _partitionClass[l];
				for (int m = 0; m < _classDimensions[num4]; m++)
				{
					list.Add((int)packet.ReadBits(num3));
				}
			}
			_xList = list.ToArray();
			_lNeigh = new int[list.Count];
			_hNeigh = new int[list.Count];
			_sortIdx = new int[list.Count];
			_sortIdx[0] = 0;
			_sortIdx[1] = 1;
			for (int n = 2; n < _lNeigh.Length; n++)
			{
				_lNeigh[n] = 0;
				_hNeigh[n] = 1;
				_sortIdx[n] = n;
				for (int num5 = 2; num5 < n; num5++)
				{
					int num6 = _xList[num5];
					if (num6 < _xList[n])
					{
						if (num6 > _xList[_lNeigh[n]])
						{
							_lNeigh[n] = num5;
						}
					}
					else if (num6 < _xList[_hNeigh[n]])
					{
						_hNeigh[n] = num5;
					}
				}
			}
			for (int num7 = 0; num7 < _sortIdx.Length - 1; num7++)
			{
				for (int num8 = num7 + 1; num8 < _sortIdx.Length; num8++)
				{
					if (_xList[num7] == _xList[num8])
					{
						throw new InvalidDataException();
					}
					if (_xList[_sortIdx[num7]] > _xList[_sortIdx[num8]])
					{
						int num9 = _sortIdx[num7];
						_sortIdx[num7] = _sortIdx[num8];
						_sortIdx[num8] = num9;
					}
				}
			}
		}

		public IFloorData Unpack(IPacket packet, int blockSize, int channel)
		{
			Data data = new Data();
			if (packet.ReadBit())
			{
				int num = 2;
				data.Posts[0] = (int)packet.ReadBits(_yBits);
				data.Posts[1] = (int)packet.ReadBits(_yBits);
				for (int i = 0; i < _partitionClass.Length; i++)
				{
					int num2 = _partitionClass[i];
					int num3 = _classDimensions[num2];
					int num4 = _classSubclasses[num2];
					int num5 = (1 << num4) - 1;
					uint num6 = 0u;
					if (num4 > 0 && (num6 = (uint)_classMasterbooks[num2].DecodeScalar(packet)) == uint.MaxValue)
					{
						num = 0;
						break;
					}
					for (int j = 0; j < num3; j++)
					{
						ICodebook codebook = _subclassBooks[num2][num6 & num5];
						num6 >>= num4;
						if (codebook != null && (data.Posts[num] = codebook.DecodeScalar(packet)) == -1)
						{
							num = 0;
							i = _partitionClass.Length;
							break;
						}
						num++;
					}
				}
				data.PostCount = num;
			}
			return data;
		}

		public void Apply(IFloorData floorData, int blockSize, float[] residue)
		{
			if (!(floorData is Data data))
			{
				throw new ArgumentException("Incorrect packet data!", "packetData");
			}
			int num = blockSize / 2;
			if (data.PostCount > 0)
			{
				bool[] array = UnwrapPosts(data);
				int num2 = 0;
				int num3 = data.Posts[0] * _multiplier;
				for (int i = 1; i < data.PostCount; i++)
				{
					int num4 = _sortIdx[i];
					if (array[num4])
					{
						int num5 = _xList[num4];
						int num6 = data.Posts[num4] * _multiplier;
						if (num2 < num)
						{
							RenderLineMulti(num2, num3, Math.Min(num5, num), num6, residue);
						}
						num2 = num5;
						num3 = num6;
					}
					if (num2 >= num)
					{
						break;
					}
				}
				if (num2 < num)
				{
					RenderLineMulti(num2, num3, num, num3, residue);
				}
			}
			else
			{
				Array.Clear(residue, 0, num);
			}
		}

		private bool[] UnwrapPosts(Data data)
		{
			bool[] array = new bool[64];
			array[0] = true;
			array[1] = true;
			int[] array2 = new int[64];
			array2[0] = data.Posts[0];
			array2[1] = data.Posts[1];
			for (int i = 2; i < data.PostCount; i++)
			{
				int num = _lNeigh[i];
				int num2 = _hNeigh[i];
				int num3 = RenderPoint(_xList[num], array2[num], _xList[num2], array2[num2], _xList[i]);
				int num4 = data.Posts[i];
				int num5 = _range - num3;
				int num6 = num3;
				int num7 = ((num5 >= num6) ? (num6 * 2) : (num5 * 2));
				if (num4 != 0)
				{
					array[num] = true;
					array[num2] = true;
					array[i] = true;
					if (num4 >= num7)
					{
						if (num5 > num6)
						{
							array2[i] = num4 - num6 + num3;
						}
						else
						{
							array2[i] = num3 - num4 + num5 - 1;
						}
					}
					else if (num4 % 2 == 1)
					{
						array2[i] = num3 - (num4 + 1) / 2;
					}
					else
					{
						array2[i] = num3 + num4 / 2;
					}
				}
				else
				{
					array[i] = false;
					array2[i] = num3;
				}
			}
			for (int j = 0; j < data.PostCount; j++)
			{
				data.Posts[j] = array2[j];
			}
			return array;
		}

		private int RenderPoint(int x0, int y0, int x1, int y1, int X)
		{
			int num = y1 - y0;
			int num2 = x1 - x0;
			int num3 = Math.Abs(num) * (X - x0) / num2;
			if (num < 0)
			{
				return y0 - num3;
			}
			return y0 + num3;
		}

		private void RenderLineMulti(int x0, int y0, int x1, int y1, float[] v)
		{
			int num = y1 - y0;
			int num2 = x1 - x0;
			int num3 = Math.Abs(num);
			int num4 = 1 - ((num >> 31) & 1) * 2;
			int num5 = num / num2;
			int num6 = x0;
			int num7 = y0;
			int num8 = -num2;
			v[x0] *= inverse_dB_table[y0];
			num3 -= Math.Abs(num5) * num2;
			while (++num6 < x1)
			{
				num7 += num5;
				num8 += num3;
				if (num8 >= 0)
				{
					num8 -= num2;
					num7 += num4;
				}
				v[num6] *= inverse_dB_table[num7];
			}
		}
	}
	internal class Huffman : IHuffman, IComparer<HuffmanListNode>
	{
		private const int MAX_TABLE_BITS = 10;

		public int TableBits { get; private set; }

		public IReadOnlyList<HuffmanListNode> PrefixTree { get; private set; }

		public IReadOnlyList<HuffmanListNode> OverflowList { get; private set; }

		public void GenerateTable(IReadOnlyList<int> values, int[] lengthList, int[] codeList)
		{
			HuffmanListNode[] array = new HuffmanListNode[lengthList.Length];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new HuffmanListNode
				{
					Value = values[i],
					Length = ((lengthList[i] <= 0) ? 99999 : lengthList[i]),
					Bits = codeList[i],
					Mask = (1 << lengthList[i]) - 1
				};
				if (lengthList[i] > 0 && num < lengthList[i])
				{
					num = lengthList[i];
				}
			}
			Array.Sort(array, 0, array.Length, this);
			int num2 = ((num > 10) ? 10 : num);
			List<HuffmanListNode> list = new List<HuffmanListNode>(1 << num2);
			List<HuffmanListNode> list2 = null;
			for (int j = 0; j < array.Length && array[j].Length < 99999; j++)
			{
				int length = array[j].Length;
				if (length > num2)
				{
					list2 = new List<HuffmanListNode>(array.Length - j);
					for (; j < array.Length && array[j].Length < 99999; j++)
					{
						list2.Add(array[j]);
					}
					continue;
				}
				int num3 = 1 << num2 - length;
				HuffmanListNode huffmanListNode = array[j];
				for (int k = 0; k < num3; k++)
				{
					int num4 = (k << length) | huffmanListNode.Bits;
					while (list.Count <= num4)
					{
						list.Add(null);
					}
					list[num4] = huffmanListNode;
				}
			}
			while (list.Count < 1 << num2)
			{
				list.Add(null);
			}
			TableBits = num2;
			PrefixTree = list;
			OverflowList = list2;
		}

		int IComparer<HuffmanListNode>.Compare(HuffmanListNode x, HuffmanListNode y)
		{
			int num = x.Length - y.Length;
			if (num == 0)
			{
				return x.Bits - y.Bits;
			}
			return num;
		}
	}
	/// <summary>
	///  Old interface, current version moved to Contracts.IContainerReader
	/// </summary>
	[Obsolete("Moved to NVorbis.Contracts.IContainerReader", true)]
	public interface IContainerReader : NVorbis.Contracts.IContainerReader, IDisposable
	{
		/// <summary>
		/// Gets the list of stream serials found in the container so far.
		/// </summary>
		[Obsolete("Use Streams.Select(s => s.StreamSerial).ToArray() instead.", true)]
		int[] StreamSerials { get; }

		/// <summary>
		/// Gets the number of pages that have been read in the container.
		/// </summary>
		[Obsolete("No longer supported.", true)]
		int PagesRead { get; }

		/// <summary>
		/// Event raised when a new logical stream is found in the container.
		/// </summary>
		[Obsolete("Moved to NewStreamCallback.", true)]
		event EventHandler<NewStreamEventArgs> NewStream;

		/// <summary>
		/// Initializes the container and finds the first stream.
		/// </summary>
		[Obsolete("Renamed to TryInit().", true)]
		bool Init();

		/// <summary>
		/// Retrieves the total number of pages in the container.
		/// </summary>
		[Obsolete("No longer supported.", true)]
		int GetTotalPageCount();
	}
	/// <summary>
	/// Old interface, current version moved to Contracts.IPacketProvider
	/// </summary>
	[Obsolete("Moved to NVorbis.Contracts.IPacketProvider", true)]
	public interface IPacketProvider : NVorbis.Contracts.IPacketProvider
	{
		/// <summary>
		/// Gets the number of bits of overhead in this stream's container.
		/// </summary>
		[Obsolete("Moved to per-stream IStreamStats instance on IStreamDecoder.Stats or VorbisReader.Stats.", true)]
		long ContainerBits { get; }

		/// <summary>
		/// Occurs when the stream is about to change parameters.
		/// </summary>
		[Obsolete("No longer supported.", true)]
		event EventHandler ParameterChange;

		/// <summary>
		/// Retrieves the total number of pages (or frames) this stream uses.
		/// </summary>
		[Obsolete("No longer supported.", true)]
		int GetTotalPageCount();

		/// <summary>
		/// Retrieves the packet specified from the stream.
		/// </summary>
		[Obsolete("Getting a packet by index is no longer supported.", true)]
		DataPacket GetPacket(int packetIndex);

		/// <summary>
		/// Finds the packet index to the granule position specified in the current stream.
		/// </summary>
		[Obsolete("Moved to long SeekTo(long, int, GetPacketGranuleCount)", true)]
		DataPacket FindPacket(long granulePos, Func<DataPacket, DataPacket, int> packetGranuleCountCallback);

		/// <summary>
		/// Sets the next packet to be returned, applying a pre-roll as necessary.
		/// </summary>
		[Obsolete("Seeking to a specified packet is no longer supported.  See SeekTo(...) instead.", true)]
		void SeekToPacket(DataPacket packet, int preRoll);
	}
	/// <summary>
	/// Backwards compatibility type
	/// </summary>
	[Obsolete("Moved to NVorbis.Contracts.IStreamStats", true)]
	public interface IVorbisStreamStatus : IStreamStats
	{
		/// <summary>
		/// Gets the calculated latency per page
		/// </summary>
		[Obsolete("No longer supported.", true)]
		TimeSpan PageLatency { get; }

		/// <summary>
		/// Gets the calculated latency per packet
		/// </summary>
		[Obsolete("No longer supported.", true)]
		TimeSpan PacketLatency { get; }

		/// <summary>
		/// Gets the calculated latency per second of output
		/// </summary>
		[Obsolete("No longer supported.", true)]
		TimeSpan SecondLatency { get; }

		/// <summary>
		/// Gets the number of pages read so far in the current stream
		/// </summary>
		[Obsolete("No longer supported.", true)]
		int PagesRead { get; }

		/// <summary>
		/// Gets the total number of pages in the current stream
		/// </summary>
		[Obsolete("No longer supported.", true)]
		int TotalPages { get; }

		/// <summary>
		/// Gets whether the stream has been clipped since the last reset
		/// </summary>
		[Obsolete("Use IStreamDecoder.HasClipped instead.  VorbisReader.HasClipped will return the same value for the stream it is handling.", true)]
		bool Clipped { get; }
	}
	internal class Mapping : IMapping
	{
		private IMdct _mdct;

		private int[] _couplingAngle;

		private int[] _couplingMangitude;

		private IFloor[] _submapFloor;

		private IResidue[] _submapResidue;

		private IFloor[] _channelFloor;

		private IResidue[] _channelResidue;

		public void Init(IPacket packet, int channels, IFloor[] floors, IResidue[] residues, IMdct mdct)
		{
			int num = 1;
			if (packet.ReadBit())
			{
				num += (int)packet.ReadBits(4);
			}
			int num2 = 0;
			if (packet.ReadBit())
			{
				num2 = (int)packet.ReadBits(8) + 1;
			}
			int count = Utils.ilog(channels - 1);
			_couplingAngle = new int[num2];
			_couplingMangitude = new int[num2];
			for (int i = 0; i < num2; i++)
			{
				int num3 = (int)packet.ReadBits(count);
				int num4 = (int)packet.ReadBits(count);
				if (num3 == num4 || num3 > channels - 1 || num4 > channels - 1)
				{
					throw new InvalidDataException("Invalid magnitude or angle in mapping header!");
				}
				_couplingAngle[i] = num4;
				_couplingMangitude[i] = num3;
			}
			if (packet.ReadBits(2) != 0L)
			{
				throw new InvalidDataException("Reserved bits not 0 in mapping header.");
			}
			int[] array = new int[channels];
			if (num > 1)
			{
				for (int j = 0; j < channels; j++)
				{
					array[j] = (int)packet.ReadBits(4);
					if (array[j] > num)
					{
						throw new InvalidDataException("Invalid channel mux submap index in mapping header!");
					}
				}
			}
			_submapFloor = new IFloor[num];
			_submapResidue = new IResidue[num];
			for (int k = 0; k < num; k++)
			{
				packet.SkipBits(8);
				int num5 = (int)packet.ReadBits(8);
				if (num5 >= floors.Length)
				{
					throw new InvalidDataException("Invalid floor number in mapping header!");
				}
				int num6 = (int)packet.ReadBits(8);
				if (num6 >= residues.Length)
				{
					throw new InvalidDataException("Invalid residue number in mapping header!");
				}
				_submapFloor[k] = floors[num5];
				_submapResidue[k] = residues[num6];
			}
			_channelFloor = new IFloor[channels];
			_channelResidue = new IResidue[channels];
			for (int l = 0; l < channels; l++)
			{
				_channelFloor[l] = _submapFloor[array[l]];
				_channelResidue[l] = _submapResidue[array[l]];
			}
			_mdct = mdct;
		}

		public void DecodePacket(IPacket packet, int blockSize, int channels, float[][] buffer)
		{
			int num = blockSize >> 1;
			IFloorData[] array = new IFloorData[_channelFloor.Length];
			bool[] array2 = new bool[_channelFloor.Length];
			for (int i = 0; i < _channelFloor.Length; i++)
			{
				array[i] = _channelFloor[i].Unpack(packet, blockSize, i);
				array2[i] = !array[i].ExecuteChannel;
				Array.Clear(buffer[i], 0, num);
			}
			for (int j = 0; j < _couplingAngle.Length; j++)
			{
				if (array[_couplingAngle[j]].ExecuteChannel || array[_couplingMangitude[j]].ExecuteChannel)
				{
					array[_couplingAngle[j]].ForceEnergy = true;
					array[_couplingMangitude[j]].ForceEnergy = true;
				}
			}
			for (int k = 0; k < _submapFloor.Length; k++)
			{
				for (int l = 0; l < _channelFloor.Length; l++)
				{
					if (_submapFloor[k] != _channelFloor[l] || _submapResidue[k] != _channelResidue[l])
					{
						array[l].ForceNoEnergy = true;
					}
				}
				_submapResidue[k].Decode(packet, array2, blockSize, buffer);
			}
			for (int num2 = _couplingAngle.Length - 1; num2 >= 0; num2--)
			{
				if (array[_couplingAngle[num2]].ExecuteChannel || array[_couplingMangitude[num2]].ExecuteChannel)
				{
					float[] array3 = buffer[_couplingMangitude[num2]];
					float[] array4 = buffer[_couplingAngle[num2]];
					for (int m = 0; m < num; m++)
					{
						float num3 = array3[m];
						float num4 = array4[m];
						float num5;
						float num6;
						if (num3 > 0f)
						{
							if (num4 > 0f)
							{
								num5 = num3;
								num6 = num3 - num4;
							}
							else
							{
								num6 = num3;
								num5 = num3 + num4;
							}
						}
						else if (num4 > 0f)
						{
							num5 = num3;
							num6 = num3 + num4;
						}
						else
						{
							num6 = num3;
							num5 = num3 - num4;
						}
						array3[m] = num5;
						array4[m] = num6;
					}
				}
			}
			for (int n = 0; n < _channelFloor.Length; n++)
			{
				if (array[n].ExecuteChannel)
				{
					_channelFloor[n].Apply(array[n], blockSize, buffer[n]);
					_mdct.Reverse(buffer[n], blockSize);
				}
				else
				{
					Array.Clear(buffer[n], num, num);
				}
			}
		}
	}
	internal class Mdct : IMdct
	{
		private class MdctImpl
		{
			private readonly int _n;

			private readonly int _n2;

			private readonly int _n4;

			private readonly int _n8;

			private readonly int _ld;

			private readonly float[] _a;

			private readonly float[] _b;

			private readonly float[] _c;

			private readonly ushort[] _bitrev;

			public MdctImpl(int n)
			{
				_n = n;
				_n2 = n >> 1;
				_n4 = _n2 >> 1;
				_n8 = _n4 >> 1;
				_ld = Utils.ilog(n) - 1;
				_a = new float[_n2];
				_b = new float[_n2];
				_c = new float[_n4];
				int num2;
				int num = (num2 = 0);
				while (num < _n4)
				{
					_a[num2] = (float)Math.Cos((float)(4 * num) * MathF.PI / (float)n);
					_a[num2 + 1] = (float)(0.0 - Math.Sin((float)(4 * num) * MathF.PI / (float)n));
					_b[num2] = (float)Math.Cos((float)(num2 + 1) * MathF.PI / (float)n / 2f) * 0.5f;
					_b[num2 + 1] = (float)Math.Sin((float)(num2 + 1) * MathF.PI / (float)n / 2f) * 0.5f;
					num++;
					num2 += 2;
				}
				num = (num2 = 0);
				while (num < _n8)
				{
					_c[num2] = (float)Math.Cos((float)(2 * (num2 + 1)) * MathF.PI / (float)n);
					_c[num2 + 1] = (float)(0.0 - Math.Sin((float)(2 * (num2 + 1)) * MathF.PI / (float)n));
					num++;
					num2 += 2;
				}
				_bitrev = new ushort[_n8];
				for (int i = 0; i < _n8; i++)
				{
					_bitrev[i] = (ushort)(Utils.BitReverse((uint)i, _ld - 3) << 2);
				}
			}

			internal void CalcReverse(float[] buffer)
			{
				float[] array = new float[_n2];
				int num = _n2 - 2;
				int num2 = 0;
				int i = 0;
				for (int n = _n2; i != n; i += 4)
				{
					array[num + 1] = buffer[i] * _a[num2] - buffer[i + 2] * _a[num2 + 1];
					array[num] = buffer[i] * _a[num2 + 1] + buffer[i + 2] * _a[num2];
					num -= 2;
					num2 += 2;
				}
				i = _n2 - 3;
				while (num >= 0)
				{
					array[num + 1] = (0f - buffer[i + 2]) * _a[num2] - (0f - buffer[i]) * _a[num2 + 1];
					array[num] = (0f - buffer[i + 2]) * _a[num2 + 1] + (0f - buffer[i]) * _a[num2];
					num -= 2;
					num2 += 2;
					i -= 4;
				}
				float[] array2 = array;
				int num3 = _n2 - 8;
				int num4 = _n4;
				int num5 = 0;
				int num6 = _n4;
				int num7 = 0;
				while (num3 >= 0)
				{
					float num8 = array2[num4 + 1] - array2[num5 + 1];
					float num9 = array2[num4] - array2[num5];
					buffer[num6 + 1] = array2[num4 + 1] + array2[num5 + 1];
					buffer[num6] = array2[num4] + array2[num5];
					buffer[num7 + 1] = num8 * _a[num3 + 4] - num9 * _a[num3 + 5];
					buffer[num7] = num9 * _a[num3 + 4] + num8 * _a[num3 + 5];
					num8 = array2[num4 + 3] - array2[num5 + 3];
					num9 = array2[num4 + 2] - array2[num5 + 2];
					buffer[num6 + 3] = array2[num4 + 3] + array2[num5 + 3];
					buffer[num6 + 2] = array2[num4 + 2] + array2[num5 + 2];
					buffer[num7 + 3] = num8 * _a[num3] - num9 * _a[num3 + 1];
					buffer[num7 + 2] = num9 * _a[num3] + num8 * _a[num3 + 1];
					num3 -= 8;
					num6 += 4;
					num7 += 4;
					num4 += 4;
					num5 += 4;
				}
				int n2 = _n >> 4;
				int num10 = _n2 - 1;
				_ = _n4;
				step3_iter0_loop(n2, buffer, num10 - 0, -_n8);
				step3_iter0_loop(_n >> 4, buffer, _n2 - 1 - _n4, -_n8);
				int lim = _n >> 5;
				int num11 = _n2 - 1;
				_ = _n8;
				step3_inner_r_loop(lim, buffer, num11 - 0, -(_n >> 4), 16);
				step3_inner_r_loop(_n >> 5, buffer, _n2 - 1 - _n8, -(_n >> 4), 16);
				step3_inner_r_loop(_n >> 5, buffer, _n2 - 1 - _n8 * 2, -(_n >> 4), 16);
				step3_inner_r_loop(_n >> 5, buffer, _n2 - 1 - _n8 * 3, -(_n >> 4), 16);
				int j;
				for (j = 2; j < _ld - 3 >> 1; j++)
				{
					int num12 = _n >> j + 2;
					int num13 = num12 >> 1;
					int num14 = 1 << j + 1;
					for (int k = 0; k < num14; k++)
					{
						step3_inner_r_loop(_n >> j + 4, buffer, _n2 - 1 - num12 * k, -num13, 1 << j + 3);
					}
				}
				for (; j < _ld - 6; j++)
				{
					int num15 = _n >> j + 2;
					int num16 = 1 << j + 3;
					int num17 = num15 >> 1;
					int num18 = _n >> j + 6;
					int n3 = 1 << j + 1;
					int num19 = _n2 - 1;
					int num20 = 0;
					for (int num21 = num18; num21 > 0; num21--)
					{
						step3_inner_s_loop(n3, buffer, num19, -num17, num20, num16, num15);
						num20 += num16 * 4;
						num19 -= 8;
					}
				}
				step3_inner_s_loop_ld654(_n >> 5, buffer, _n2 - 1, _n);
				int num22 = 0;
				int num23 = _n4 - 4;
				int num24 = _n2 - 4;
				while (num23 >= 0)
				{
					int num25 = _bitrev[num22];
					array2[num24 + 3] = buffer[num25];
					array2[num24 + 2] = buffer[num25 + 1];
					array2[num23 + 3] = buffer[num25 + 2];
					array2[num23 + 2] = buffer[num25 + 3];
					num25 = _bitrev[num22 + 1];
					array2[num24 + 1] = buffer[num25];
					array2[num24] = buffer[num25 + 1];
					array2[num23 + 1] = buffer[num25 + 2];
					array2[num23] = buffer[num25 + 3];
					num23 -= 4;
					num24 -= 4;
					num22 += 2;
				}
				int num26 = 0;
				int num27 = 0;
				int num28 = _n2 - 4;
				while (num27 < num28)
				{
					float num29 = array2[num27] - array2[num28 + 2];
					float num30 = array2[num27 + 1] + array2[num28 + 3];
					float num31 = _c[num26 + 1] * num29 + _c[num26] * num30;
					float num32 = _c[num26 + 1] * num30 - _c[num26] * num29;
					float num33 = array2[num27] + array2[num28 + 2];
					float num34 = array2[num27 + 1] - array2[num28 + 3];
					array2[num27] = num33 + num31;
					array2[num27 + 1] = num34 + num32;
					array2[num28 + 2] = num33 - num31;
					array2[num28 + 3] = num32 - num34;
					num29 = array2[num27 + 2] - array2[num28];
					num30 = array2[num27 + 3] + array2[num28 + 1];
					num31 = _c[num26 + 3] * num29 + _c[num26 + 2] * num30;
					num32 = _c[num26 + 3] * num30 - _c[num26 + 2] * num29;
					num33 = array2[num27 + 2] + array2[num28];
					num34 = array2[num27 + 3] - array2[num28 + 1];
					array2[num27 + 2] = num33 + num31;
					array2[num27 + 3] = num34 + num32;
					array2[num28] = num33 - num31;
					array2[num28 + 1] = num32 - num34;
					num26 += 4;
					num27 += 4;
					num28 -= 4;
				}
				int num35 = _n2 - 8;
				int num36 = _n2 - 8;
				int num37 = 0;
				int num38 = _n2 - 4;
				int num39 = _n2;
				int num40 = _n - 4;
				while (num36 >= 0)
				{
					float num41 = array[num36 + 6] * _b[num35 + 7] - array[num36 + 7] * _b[num35 + 6];
					float num42 = (0f - array[num36 + 6]) * _b[num35 + 6] - array[num36 + 7] * _b[num35 + 7];
					buffer[num37] = num41;
					buffer[num38 + 3] = 0f - num41;
					buffer[num39] = num42;
					buffer[num40 + 3] = num42;
					float num43 = array[num36 + 4] * _b[num35 + 5] - array[num36 + 5] * _b[num35 + 4];
					float num44 = (0f - array[num36 + 4]) * _b[num35 + 4] - array[num36 + 5] * _b[num35 + 5];
					buffer[num37 + 1] = num43;
					buffer[num38 + 2] = 0f - num43;
					buffer[num39 + 1] = num44;
					buffer[num40 + 2] = num44;
					num41 = array[num36 + 2] * _b[num35 + 3] - array[num36 + 3] * _b[num35 + 2];
					num42 = (0f - array[num36 + 2]) * _b[num35 + 2] - array[num36 + 3] * _b[num35 + 3];
					buffer[num37 + 2] = num41;
					buffer[num38 + 1] = 0f - num41;
					buffer[num39 + 2] = num42;
					buffer[num40 + 1] = num42;
					num43 = array[num36] * _b[num35 + 1] - array[num36 + 1] * _b[num35];
					num44 = (0f - array[num36]) * _b[num35] - array[num36 + 1] * _b[num35 + 1];
					buffer[num37 + 3] = num43;
					buffer[num38] = 0f - num43;
					buffer[num39 + 3] = num44;
					buffer[num40] = num44;
					num35 -= 8;
					num36 -= 8;
					num37 += 4;
					num39 += 4;
					num38 -= 4;
					num40 -= 4;
				}
			}

			private void step3_iter0_loop(int n, float[] e, int i_off, int k_off)
			{
				int num = i_off;
				int num2 = num + k_off;
				int num3 = 0;
				for (int num4 = n >> 2; num4 > 0; num4--)
				{
					float num5 = e[num] - e[num2];
					float num6 = e[num - 1] - e[num2 - 1];
					e[num] += e[num2];
					e[num - 1] += e[num2 - 1];
					e[num2] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 1] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += 8;
					num5 = e[num - 2] - e[num2 - 2];
					num6 = e[num - 3] - e[num2 - 3];
					e[num - 2] += e[num2 - 2];
					e[num - 3] += e[num2 - 3];
					e[num2 - 2] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 3] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += 8;
					num5 = e[num - 4] - e[num2 - 4];
					num6 = e[num - 5] - e[num2 - 5];
					e[num - 4] += e[num2 - 4];
					e[num - 5] += e[num2 - 5];
					e[num2 - 4] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 5] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += 8;
					num5 = e[num - 6] - e[num2 - 6];
					num6 = e[num - 7] - e[num2 - 7];
					e[num - 6] += e[num2 - 6];
					e[num - 7] += e[num2 - 7];
					e[num2 - 6] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 7] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += 8;
					num -= 8;
					num2 -= 8;
				}
			}

			private void step3_inner_r_loop(int lim, float[] e, int d0, int k_off, int k1)
			{
				int num = d0;
				int num2 = num + k_off;
				int num3 = 0;
				for (int num4 = lim >> 2; num4 > 0; num4--)
				{
					float num5 = e[num] - e[num2];
					float num6 = e[num - 1] - e[num2 - 1];
					e[num] += e[num2];
					e[num - 1] += e[num2 - 1];
					e[num2] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 1] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += k1;
					num5 = e[num - 2] - e[num2 - 2];
					num6 = e[num - 3] - e[num2 - 3];
					e[num - 2] += e[num2 - 2];
					e[num - 3] += e[num2 - 3];
					e[num2 - 2] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 3] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += k1;
					num5 = e[num - 4] - e[num2 - 4];
					num6 = e[num - 5] - e[num2 - 5];
					e[num - 4] += e[num2 - 4];
					e[num - 5] += e[num2 - 5];
					e[num2 - 4] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 5] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += k1;
					num5 = e[num - 6] - e[num2 - 6];
					num6 = e[num - 7] - e[num2 - 7];
					e[num - 6] += e[num2 - 6];
					e[num - 7] += e[num2 - 7];
					e[num2 - 6] = num5 * _a[num3] - num6 * _a[num3 + 1];
					e[num2 - 7] = num6 * _a[num3] + num5 * _a[num3 + 1];
					num3 += k1;
					num -= 8;
					num2 -= 8;
				}
			}

			private void step3_inner_s_loop(int n, float[] e, int i_off, int k_off, int a, int a_off, int k0)
			{
				float num = _a[a];
				float num2 = _a[a + 1];
				float num3 = _a[a + a_off];
				float num4 = _a[a + a_off + 1];
				float num5 = _a[a + a_off * 2];
				float num6 = _a[a + a_off * 2 + 1];
				float num7 = _a[a + a_off * 3];
				float num8 = _a[a + a_off * 3 + 1];
				int num9 = i_off;
				int num10 = num9 + k_off;
				for (int num11 = n; num11 > 0; num11--)
				{
					float num12 = e[num9] - e[num10];
					float num13 = e[num9 - 1] - e[num10 - 1];
					e[num9] += e[num10];
					e[num9 - 1] += e[num10 - 1];
					e[num10] = num12 * num - num13 * num2;
					e[num10 - 1] = num13 * num + num12 * num2;
					num12 = e[num9 - 2] - e[num10 - 2];
					num13 = e[num9 - 3] - e[num10 - 3];
					e[num9 - 2] += e[num10 - 2];
					e[num9 - 3] += e[num10 - 3];
					e[num10 - 2] = num12 * num3 - num13 * num4;
					e[num10 - 3] = num13 * num3 + num12 * num4;
					num12 = e[num9 - 4] - e[num10 - 4];
					num13 = e[num9 - 5] - e[num10 - 5];
					e[num9 - 4] += e[num10 - 4];
					e[num9 - 5] += e[num10 - 5];
					e[num10 - 4] = num12 * num5 - num13 * num6;
					e[num10 - 5] = num13 * num5 + num12 * num6;
					num12 = e[num9 - 6] - e[num10 - 6];
					num13 = e[num9 - 7] - e[num10 - 7];
					e[num9 - 6] += e[num10 - 6];
					e[num9 - 7] += e[num10 - 7];
					e[num10 - 6] = num12 * num7 - num13 * num8;
					e[num10 - 7] = num13 * num7 + num12 * num8;
					num9 -= k0;
					num10 -= k0;
				}
			}

			private void step3_inner_s_loop_ld654(int n, float[] e, int i_off, int base_n)
			{
				int num = base_n >> 3;
				float num2 = _a[num];
				int num3 = i_off;
				int num4 = num3 - 16 * n;
				while (num3 > num4)
				{
					float num5 = e[num3] - e[num3 - 8];
					float num6 = e[num3 - 1] - e[num3 - 9];
					e[num3] += e[num3 - 8];
					e[num3 - 1] += e[num3 - 9];
					e[num3 - 8] = num5;
					e[num3 - 9] = num6;
					num5 = e[num3 - 2] - e[num3 - 10];
					num6 = e[num3 - 3] - e[num3 - 11];
					e[num3 - 2] += e[num3 - 10];
					e[num3 - 3] += e[num3 - 11];
					e[num3 - 10] = (num5 + num6) * num2;
					e[num3 - 11] = (num6 - num5) * num2;
					num5 = e[num3 - 12] - e[num3 - 4];
					num6 = e[num3 - 5] - e[num3 - 13];
					e[num3 - 4] += e[num3 - 12];
					e[num3 - 5] += e[num3 - 13];
					e[num3 - 12] = num6;
					e[num3 - 13] = num5;
					num5 = e[num3 - 14] - e[num3 - 6];
					num6 = e[num3 - 7] - e[num3 - 15];
					e[num3 - 6] += e[num3 - 14];
					e[num3 - 7] += e[num3 - 15];
					e[num3 - 14] = (num5 + num6) * num2;
					e[num3 - 15] = (num5 - num6) * num2;
					iter_54(e, num3);
					iter_54(e, num3 - 8);
					num3 -= 16;
				}
			}

			private void iter_54(float[] e, int z)
			{
				float num = e[z] - e[z - 4];
				float num2 = e[z] + e[z - 4];
				float num3 = e[z - 2] + e[z - 6];
				float num4 = e[z - 2] - e[z - 6];
				e[z] = num2 + num3;
				e[z - 2] = num2 - num3;
				float num5 = e[z - 3] - e[z - 7];
				e[z - 4] = num + num5;
				e[z - 6] = num - num5;
				float num6 = e[z - 1] - e[z - 5];
				float num7 = e[z - 1] + e[z - 5];
				float num8 = e[z - 3] + e[z - 7];
				e[z - 1] = num7 + num8;
				e[z - 3] = num7 - num8;
				e[z - 5] = num6 - num4;
				e[z - 7] = num6 + num4;
			}
		}

		private const float M_PI = MathF.PI;

		private Dictionary<int, MdctImpl> _setupCache = new Dictionary<int, MdctImpl>();

		public void Reverse(float[] samples, int sampleCount)
		{
			if (!_setupCache.TryGetValue(sampleCount, out var value))
			{
				value = new MdctImpl(sampleCount);
				_setupCache[sampleCount] = value;
			}
			value.CalcReverse(samples);
		}
	}
	internal class Mode : IMode
	{
		private struct OverlapInfo
		{
			public int PacketStartIndex;

			public int PacketTotalLength;

			public int PacketValidLength;
		}

		private const float M_PI2 = MathF.PI / 2f;

		private int _channels;

		private bool _blockFlag;

		private int _blockSize;

		private IMapping _mapping;

		private float[][] _windows;

		private OverlapInfo[] _overlapInfo;

		public void Init(IPacket packet, int channels, int block0Size, int block1Size, IMapping[] mappings)
		{
			_channels = channels;
			_blockFlag = packet.ReadBit();
			if (packet.ReadBits(32) != 0L)
			{
				throw new InvalidDataException("Mode header had invalid window or transform type!");
			}
			int num = (int)packet.ReadBits(8);
			if (num >= mappings.Length)
			{
				throw new InvalidDataException("Mode header had invalid mapping index!");
			}
			_mapping = mappings[num];
			if (_blockFlag)
			{
				_blockSize = block1Size;
				_windows = new float[4][]
				{
					CalcWindow(block0Size, block1Size, block0Size),
					CalcWindow(block1Size, block1Size, block0Size),
					CalcWindow(block0Size, block1Size, block1Size),
					CalcWindow(block1Size, block1Size, block1Size)
				};
				_overlapInfo = new OverlapInfo[4]
				{
					CalcOverlap(block0Size, block1Size, block0Size),
					CalcOverlap(block1Size, block1Size, block0Size),
					CalcOverlap(block0Size, block1Size, block1Size),
					CalcOverlap(block1Size, block1Size, block1Size)
				};
			}
			else
			{
				_blockSize = block0Size;
				_windows = new float[1][] { CalcWindow(block0Size, block0Size, block0Size) };
			}
		}

		private static float[] CalcWindow(int prevBlockSize, int blockSize, int nextBlockSize)
		{
			float[] array = new float[blockSize];
			int num = prevBlockSize / 2;
			int num2 = nextBlockSize / 2;
			int num3 = blockSize / 4 - num / 2;
			int num4 = blockSize - blockSize / 4 - num2 / 2;
			for (int i = 0; i < num; i++)
			{
				float num5 = (float)Math.Sin(((double)i + 0.5) / (double)num * 1.5707963705062866);
				num5 *= num5;
				array[num3 + i] = (float)Math.Sin(num5 * (MathF.PI / 2f));
			}
			for (int j = num3 + num; j < num4; j++)
			{
				array[j] = 1f;
			}
			for (int k = 0; k < num2; k++)
			{
				float num6 = (float)Math.Sin(((double)(num2 - k) - 0.5) / (double)num2 * 1.5707963705062866);
				num6 *= num6;
				array[num4 + k] = (float)Math.Sin(num6 * (MathF.PI / 2f));
			}
			return array;
		}

		private static OverlapInfo CalcOverlap(int prevBlockSize, int blockSize, int nextBlockSize)
		{
			int num = prevBlockSize / 4;
			int num2 = nextBlockSize / 4;
			int packetStartIndex = blockSize / 4 - num;
			int num3 = blockSize / 4 * 3 + num2;
			int packetValidLength = num3 - num2 * 2;
			return new OverlapInfo
			{
				PacketStartIndex = packetStartIndex,
				PacketValidLength = packetValidLength,
				PacketTotalLength = num3
			};
		}

		private bool GetPacketInfo(IPacket packet, out int windowIndex, out int packetStartIndex, out int packetValidLength, out int packetTotalLength)
		{
			if (packet.IsShort)
			{
				windowIndex = 0;
				packetStartIndex = 0;
				packetValidLength = 0;
				packetTotalLength = 0;
				return false;
			}
			if (_blockFlag)
			{
				bool flag = packet.ReadBit();
				bool flag2 = packet.ReadBit();
				windowIndex = (flag ? 1 : 0) + (flag2 ? 2 : 0);
				OverlapInfo overlapInfo = _overlapInfo[windowIndex];
				packetStartIndex = overlapInfo.PacketStartIndex;
				packetValidLength = overlapInfo.PacketValidLength;
				packetTotalLength = overlapInfo.PacketTotalLength;
			}
			else
			{
				windowIndex = 0;
				packetStartIndex = 0;
				packetValidLength = _blockSize / 2;
				packetTotalLength = _blockSize;
			}
			return true;
		}

		public bool Decode(IPacket packet, float[][] buffer, out int packetStartindex, out int packetValidLength, out int packetTotalLength)
		{
			if (GetPacketInfo(packet, out var windowIndex, out packetStartindex, out packetValidLength, out packetTotalLength))
			{
				_mapping.DecodePacket(packet, _blockSize, _channels, buffer);
				float[] array = _windows[windowIndex];
				for (int i = 0; i < _blockSize; i++)
				{
					for (int j = 0; j < _channels; j++)
					{
						buffer[j][i] *= array[i];
					}
				}
				return true;
			}
			return false;
		}

		public int GetPacketSampleCount(IPacket packet)
		{
			GetPacketInfo(packet, out var _, out var packetStartIndex, out var packetValidLength, out var _);
			return packetValidLength - packetStartIndex;
		}
	}
	/// <summary>
	/// Event data for when a new logical stream is found in a container.
	/// </summary>
	[Serializable]
	public class NewStreamEventArgs : EventArgs
	{
		/// <summary>
		/// Gets new the <see cref="T:NVorbis.Contracts.IStreamDecoder" /> instance.
		/// </summary>
		public IStreamDecoder StreamDecoder { get; }

		/// <summary>
		/// Gets or sets whether to ignore the logical stream associated with the packet provider.
		/// </summary>
		public bool IgnoreStream { get; set; }

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.NewStreamEventArgs" /> with the specified <see cref="T:NVorbis.Contracts.IStreamDecoder" />.
		/// </summary>
		/// <param name="streamDecoder">An <see cref="T:NVorbis.Contracts.IStreamDecoder" /> instance.</param>
		public NewStreamEventArgs(IStreamDecoder streamDecoder)
		{
			StreamDecoder = streamDecoder ?? throw new ArgumentNullException("streamDecoder");
		}
	}
	internal class Residue0 : IResidue
	{
		private int _channels;

		private int _begin;

		private int _end;

		private int _partitionSize;

		private int _classifications;

		private int _maxStages;

		private ICodebook[][] _books;

		private ICodebook _classBook;

		private int[] _cascade;

		private int[][] _decodeMap;

		private static int icount(int v)
		{
			int num = 0;
			while (v != 0)
			{
				num += v & 1;
				v >>= 1;
			}
			return num;
		}

		public virtual void Init(IPacket packet, int channels, ICodebook[] codebooks)
		{
			_begin = (int)packet.ReadBits(24);
			_end = (int)packet.ReadBits(24);
			_partitionSize = (int)packet.ReadBits(24) + 1;
			_classifications = (int)packet.ReadBits(6) + 1;
			_classBook = codebooks[(uint)packet.ReadBits(8)];
			_cascade = new int[_classifications];
			int num = 0;
			for (int i = 0; i < _classifications; i++)
			{
				int num2 = (int)packet.ReadBits(3);
				if (packet.ReadBit())
				{
					_cascade[i] = ((int)packet.ReadBits(5) << 3) | num2;
				}
				else
				{
					_cascade[i] = num2;
				}
				num += icount(_cascade[i]);
			}
			int[] array = new int[num];
			for (int j = 0; j < num; j++)
			{
				array[j] = (int)packet.ReadBits(8);
				if (codebooks[array[j]].MapType == 0)
				{
					throw new InvalidDataException();
				}
			}
			int entries = _classBook.Entries;
			int num3 = _classBook.Dimensions;
			int num4 = 1;
			while (num3 > 0)
			{
				num4 *= _classifications;
				if (num4 > entries)
				{
					throw new InvalidDataException();
				}
				num3--;
			}
			_books = new ICodebook[_classifications][];
			num = 0;
			int num5 = 0;
			for (int k = 0; k < _classifications; k++)
			{
				int num6 = Utils.ilog(_cascade[k]);
				_books[k] = new ICodebook[num6];
				if (num6 <= 0)
				{
					continue;
				}
				num5 = Math.Max(num5, num6);
				for (int l = 0; l < num6; l++)
				{
					if ((_cascade[k] & (1 << l)) > 0)
					{
						_books[k][l] = codebooks[array[num++]];
					}
				}
			}
			_maxStages = num5;
			_decodeMap = new int[num4][];
			for (int m = 0; m < num4; m++)
			{
				int num7 = m;
				int num8 = num4 / _classifications;
				_decodeMap[m] = new int[_classBook.Dimensions];
				for (int n = 0; n < _classBook.Dimensions; n++)
				{
					int num9 = num7 / num8;
					num7 -= num9 * num8;
					num8 /= _classifications;
					_decodeMap[m][n] = num9;
				}
			}
			_channels = channels;
		}

		public virtual void Decode(IPacket packet, bool[] doNotDecodeChannel, int blockSize, float[][] buffer)
		{
			int num = ((_end < blockSize / 2) ? _end : (blockSize / 2)) - _begin;
			if (num <= 0 || Array.IndexOf(doNotDecodeChannel, value: false) == -1)
			{
				return;
			}
			int num2 = num / _partitionSize;
			int num3 = (num2 + _classBook.Dimensions - 1) / _classBook.Dimensions;
			int[,][] array = new int[_channels, num3][];
			for (int i = 0; i < _maxStages; i++)
			{
				int j = 0;
				int num4 = 0;
				while (j < num2)
				{
					if (i == 0)
					{
						for (int k = 0; k < _channels; k++)
						{
							int num5 = _classBook.DecodeScalar(packet);
							if (num5 >= 0 && num5 < _decodeMap.Length)
							{
								array[k, num4] = _decodeMap[num5];
								continue;
							}
							j = num2;
							i = _maxStages;
							break;
						}
					}
					int num6 = 0;
					for (; j < num2; j++)
					{
						if (num6 >= _classBook.Dimensions)
						{
							break;
						}
						int offset = _begin + j * _partitionSize;
						for (int l = 0; l < _channels; l++)
						{
							int num7 = array[l, num4][num6];
							if ((_cascade[num7] & (1 << i)) != 0)
							{
								ICodebook codebook = _books[num7][i];
								if (codebook != null && WriteVectors(codebook, packet, buffer, l, offset, _partitionSize))
								{
									j = num2;
									i = _maxStages;
									break;
								}
							}
						}
						num6++;
					}
					num4++;
				}
			}
		}

		protected virtual bool WriteVectors(ICodebook codebook, IPacket packet, float[][] residue, int channel, int offset, int partitionSize)
		{
			float[] array = residue[channel];
			int num = partitionSize / codebook.Dimensions;
			int[] array2 = new int[num];
			for (int i = 0; i < num; i++)
			{
				if ((array2[i] = codebook.DecodeScalar(packet)) == -1)
				{
					return true;
				}
			}
			for (int j = 0; j < codebook.Dimensions; j++)
			{
				int num2 = 0;
				while (num2 < num)
				{
					array[offset] += codebook[array2[num2], j];
					num2++;
					offset++;
				}
			}
			return false;
		}
	}
	internal class Residue1 : Residue0
	{
		protected override bool WriteVectors(ICodebook codebook, IPacket packet, float[][] residue, int channel, int offset, int partitionSize)
		{
			float[] array = residue[channel];
			int num = 0;
			while (num < partitionSize)
			{
				int num2 = codebook.DecodeScalar(packet);
				if (num2 == -1)
				{
					return true;
				}
				for (int i = 0; i < codebook.Dimensions; i++)
				{
					array[offset + num] += codebook[num2, i];
					num++;
				}
			}
			return false;
		}
	}
	internal class Residue2 : Residue0
	{
		private int _channels;

		public override void Init(IPacket packet, int channels, ICodebook[] codebooks)
		{
			_channels = channels;
			base.Init(packet, 1, codebooks);
		}

		public override void Decode(IPacket packet, bool[] doNotDecodeChannel, int blockSize, float[][] buffer)
		{
			base.Decode(packet, doNotDecodeChannel, blockSize * _channels, buffer);
		}

		protected override bool WriteVectors(ICodebook codebook, IPacket packet, float[][] residue, int channel, int offset, int partitionSize)
		{
			int num = 0;
			offset /= _channels;
			int num2 = 0;
			while (num2 < partitionSize)
			{
				int num3 = codebook.DecodeScalar(packet);
				if (num3 == -1)
				{
					return true;
				}
				int num4 = 0;
				while (num4 < codebook.Dimensions)
				{
					residue[num][offset] += codebook[num3, num4];
					if (++num == _channels)
					{
						num = 0;
						offset++;
					}
					num4++;
					num2++;
				}
			}
			return false;
		}
	}
	/// <summary>
	/// Implements a stream decoder for Vorbis data.
	/// </summary>
	public sealed class StreamDecoder : IStreamDecoder, IDisposable
	{
		private NVorbis.Contracts.IPacketProvider _packetProvider;

		private IFactory _factory;

		private StreamStats _stats;

		private byte _channels;

		private int _sampleRate;

		private int _block0Size;

		private int _block1Size;

		private IMode[] _modes;

		private int _modeFieldBits;

		private string _vendor;

		private string[] _comments;

		private ITagData _tags;

		private long _currentPosition;

		private bool _hasClipped;

		private bool _hasPosition;

		private bool _eosFound;

		private float[][] _nextPacketBuf;

		private float[][] _prevPacketBuf;

		private int _prevPacketStart;

		private int _prevPacketEnd;

		private int _prevPacketStop;

		private static readonly byte[] PacketSignatureStream = new byte[11]
		{
			1, 118, 111, 114, 98, 105, 115, 0, 0, 0,
			0
		};

		private static readonly byte[] PacketSignatureComments = new byte[7] { 3, 118, 111, 114, 98, 105, 115 };

		private static readonly byte[] PacketSignatureBooks = new byte[7] { 5, 118, 111, 114, 98, 105, 115 };

		internal static Func<IFactory> CreateFactory { get; set; } = () => new Factory();

		/// <summary>
		/// Gets the number of channels in the stream.
		/// </summary>
		public int Channels => _channels;

		/// <summary>
		/// Gets the sample rate of the stream.
		/// </summary>
		public int SampleRate => _sampleRate;

		/// <summary>
		/// Gets the upper bitrate limit for the stream, if specified.
		/// </summary>
		public int UpperBitrate { get; private set; }

		/// <summary>
		/// Gets the nominal bitrate of the stream, if specified.  May be calculated from <see cref="P:NVorbis.StreamDecoder.LowerBitrate" /> and <see cref="P:NVorbis.StreamDecoder.UpperBitrate" />.
		/// </summary>
		public int NominalBitrate { get; private set; }

		/// <summary>
		/// Gets the lower bitrate limit for the stream, if specified.
		/// </summary>
		public int LowerBitrate { get; private set; }

		/// <summary>
		/// Gets the tag data from the stream's header.
		/// </summary>
		public ITagData Tags => _tags ?? (_tags = new TagData(_vendor, _comments));

		/// <summary>
		/// Gets the total duration of the decoded stream.
		/// </summary>
		public TimeSpan TotalTime => TimeSpan.FromSeconds((double)TotalSamples / (double)_sampleRate);

		/// <summary>
		/// Gets the total number of samples in the decoded stream.
		/// </summary>
		public long TotalSamples => (_packetProvider ?? throw new ObjectDisposedException("StreamDecoder")).GetGranuleCount();

		/// <summary>
		/// Gets or sets the current time position of the stream.
		/// </summary>
		public TimeSpan TimePosition
		{
			get
			{
				return TimeSpan.FromSeconds((double)_currentPosition / (double)_sampleRate);
			}
			set
			{
				SeekTo(value);
			}
		}

		/// <summary>
		/// Gets or sets the current sample position of the stream.
		/// </summary>
		public long SamplePosition
		{
			get
			{
				return _currentPosition;
			}
			set
			{
				SeekTo(value);
			}
		}

		/// <summary>
		/// Gets or sets whether to clip samples returned by <see cref="M:NVorbis.StreamDecoder.Read(System.Span{System.Single},System.Int32,System.Int32)" />.
		/// </summary>
		public bool ClipSamples { get; set; }

		/// <summary>
		/// Gets whether <see cref="M:NVorbis.StreamDecoder.Read(System.Span{System.Single},System.Int32,System.Int32)" /> has returned any clipped samples.
		/// </summary>
		public bool HasClipped => _hasClipped;

		/// <summary>
		/// Gets whether the decoder has reached the end of the stream.
		/// </summary>
		public bool IsEndOfStream
		{
			get
			{
				if (_eosFound)
				{
					return _prevPacketBuf == null;
				}
				return false;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:NVorbis.Contracts.IStreamStats" /> instance for this stream.
		/// </summary>
		public IStreamStats Stats => _stats;

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.StreamDecoder" />.
		/// </summary>
		/// <param name="packetProvider">A <see cref="T:NVorbis.Contracts.IPacketProvider" /> instance for the decoder to read from.</param>
		public StreamDecoder(NVorbis.Contracts.IPacketProvider packetProvider)
			: this(packetProvider, new Factory())
		{
		}

		internal StreamDecoder(NVorbis.Contracts.IPacketProvider packetProvider, IFactory factory)
		{
			_packetProvider = packetProvider ?? throw new ArgumentNullException("packetProvider");
			_factory = factory ?? throw new ArgumentNullException("factory");
			_stats = new StreamStats();
			_currentPosition = 0L;
			ClipSamples = true;
			IPacket packet = _packetProvider.PeekNextPacket();
			if (!ProcessHeaderPackets(packet))
			{
				_packetProvider = null;
				packet.Reset();
				throw GetInvalidStreamException(packet);
			}
		}

		private static Exception GetInvalidStreamException(IPacket packet)
		{
			try
			{
				ulong num = packet.ReadBits(64);
				if (num == 7233173838382854223L)
				{
					return new ArgumentException("Found OPUS bitstream.");
				}
				if ((num & 0xFF) == 127)
				{
					return new ArgumentException("Found FLAC bitstream.");
				}
				switch (num)
				{
				case 2314885909937746003uL:
					return new ArgumentException("Found Speex bitstream.");
				case 28254585843050854uL:
					return new ArgumentException("Found Skeleton metadata bitstream.");
				default:
					if ((num & 0xFFFFFFFFFFFF00L) == 27428895509214208L)
					{
						return new ArgumentException("Found Theora bitsream.");
					}
					return new ArgumentException("Could not find Vorbis data to decode.");
				}
			}
			finally
			{
				packet.Reset();
			}
		}

		private bool ProcessHeaderPackets(IPacket packet)
		{
			if (!ProcessHeaderPacket(packet, LoadStreamHeader, (IPacket _) =>
			{
				_packetProvider.GetNextPacket().Done();
			}))
			{
				return false;
			}
			if (!ProcessHeaderPacket(_packetProvider.GetNextPacket(), LoadComments, (IPacket pkt) =>
			{
				pkt.Done();
			}))
			{
				return false;
			}
			if (!ProcessHeaderPacket(_packetProvider.GetNextPacket(), LoadBooks, (IPacket pkt) =>
			{
				pkt.Done();
			}))
			{
				return false;
			}
			_currentPosition = 0L;
			ResetDecoder();
			return true;
		}

		private static bool ProcessHeaderPacket(IPacket packet, Func<IPacket, bool> processAction, Action<IPacket> doneAction)
		{
			if (packet != null)
			{
				try
				{
					return processAction(packet);
				}
				finally
				{
					doneAction(packet);
				}
			}
			return false;
		}

		private static bool ValidateHeader(IPacket packet, byte[] expected)
		{
			for (int i = 0; i < expected.Length; i++)
			{
				if (expected[i] != packet.ReadBits(8))
				{
					return false;
				}
			}
			return true;
		}

		private static string ReadString(IPacket packet)
		{
			int num = (int)packet.ReadBits(32);
			if (num == 0)
			{
				return string.Empty;
			}
			byte[] array = new byte[num];
			if (packet.Read(array, 0, num) < num)
			{
				throw new InvalidDataException("Could not read full string!");
			}
			return Encoding.UTF8.GetString(array);
		}

		private bool LoadStreamHeader(IPacket packet)
		{
			if (!ValidateHeader(packet, PacketSignatureStream))
			{
				return false;
			}
			_channels = (byte)packet.ReadBits(8);
			_sampleRate = (int)packet.ReadBits(32);
			UpperBitrate = (int)packet.ReadBits(32);
			NominalBitrate = (int)packet.ReadBits(32);
			LowerBitrate = (int)packet.ReadBits(32);
			_block0Size = 1 << (int)packet.ReadBits(4);
			_block1Size = 1 << (int)packet.ReadBits(4);
			if (NominalBitrate == 0 && UpperBitrate > 0 && LowerBitrate > 0)
			{
				NominalBitrate = (UpperBitrate + LowerBitrate) / 2;
			}
			_stats.SetSampleRate(_sampleRate);
			_stats.AddPacket(-1, packet.BitsRead, packet.BitsRemaining, packet.ContainerOverheadBits);
			return true;
		}

		private bool LoadComments(IPacket packet)
		{
			if (!ValidateHeader(packet, PacketSignatureComments))
			{
				return false;
			}
			_vendor = ReadString(packet);
			_comments = new string[packet.ReadBits(32)];
			for (int i = 0; i < _comments.Length; i++)
			{
				_comments[i] = ReadString(packet);
			}
			_stats.AddPacket(-1, packet.BitsRead, packet.BitsRemaining, packet.ContainerOverheadBits);
			return true;
		}

		private bool LoadBooks(IPacket packet)
		{
			if (!ValidateHeader(packet, PacketSignatureBooks))
			{
				return false;
			}
			IMdct mdct = _factory.CreateMdct();
			IHuffman huffman = _factory.CreateHuffman();
			ICodebook[] array = new ICodebook[packet.ReadBits(8) + 1];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _factory.CreateCodebook();
				array[i].Init(packet, huffman);
			}
			int num = (int)packet.ReadBits(6) + 1;
			packet.SkipBits(16 * num);
			IFloor[] array2 = new IFloor[packet.ReadBits(6) + 1];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = _factory.CreateFloor(packet);
				array2[j].Init(packet, _channels, _block0Size, _block1Size, array);
			}
			IResidue[] array3 = new IResidue[packet.ReadBits(6) + 1];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _factory.CreateResidue(packet);
				array3[k].Init(packet, _channels, array);
			}
			IMapping[] array4 = new IMapping[packet.ReadBits(6) + 1];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = _factory.CreateMapping(packet);
				array4[l].Init(packet, _channels, array2, array3, mdct);
			}
			_modes = new IMode[packet.ReadBits(6) + 1];
			for (int m = 0; m < _modes.Length; m++)
			{
				_modes[m] = _factory.CreateMode();
				_modes[m].Init(packet, _channels, _block0Size, _block1Size, array4);
			}
			if (!packet.ReadBit())
			{
				throw new InvalidDataException("Book packet did not end on correct bit!");
			}
			_modeFieldBits = Utils.ilog(_modes.Length - 1);
			_stats.AddPacket(-1, packet.BitsRead, packet.BitsRemaining, packet.ContainerOverheadBits);
			return true;
		}

		private void ResetDecoder()
		{
			_prevPacketBuf = null;
			_prevPacketStart = 0;
			_prevPacketEnd = 0;
			_prevPacketStop = 0;
			_nextPacketBuf = null;
			_eosFound = false;
			_hasClipped = false;
			_hasPosition = false;
		}

		/// <summary>
		/// Reads samples into the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer to read the samples into.</param>
		/// <param name="offset">The index to start reading samples into the buffer.</param>
		/// <param name="count">The number of samples that should be read into the buffer.  Must be a multiple of <see cref="P:NVorbis.StreamDecoder.Channels" />.</param>
		/// <returns>The number of samples read into the buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the buffer is too small or <paramref name="offset" /> is less than zero.</exception>
		/// <remarks>The data populated into <paramref name="buffer" /> is interleaved by channel in normal PCM fashion: Left, Right, Left, Right, Left, Right</remarks>
		public int Read(Span<float> buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count % _channels != 0)
			{
				throw new ArgumentOutOfRangeException("count", "Must be a multiple of Channels!");
			}
			if (_packetProvider == null)
			{
				throw new ObjectDisposedException("StreamDecoder");
			}
			if (count == 0)
			{
				return 0;
			}
			int num = offset;
			int num2 = offset + count;
			while (num < num2)
			{
				if (_prevPacketStart == _prevPacketEnd)
				{
					if (_eosFound)
					{
						_nextPacketBuf = null;
						_prevPacketBuf = null;
						break;
					}
					if (!ReadNextPacket((num - offset) / _channels, out var samplePosition))
					{
						_prevPacketEnd = _prevPacketStop;
					}
					if (samplePosition.HasValue && !_hasPosition)
					{
						_hasPosition = true;
						_currentPosition = samplePosition.Value - (_prevPacketEnd - _prevPacketStart) - (num - offset) / _channels;
					}
				}
				int num3 = Math.Min((num2 - num) / _channels, _prevPacketEnd - _prevPacketStart);
				if (num3 > 0)
				{
					num = ((!ClipSamples) ? (num + CopyBuffer(buffer, num, num3)) : (num + ClippingCopyBuffer(buffer, num, num3)));
				}
			}
			count = num - offset;
			_currentPosition += count / _channels;
			return count;
		}

		private int ClippingCopyBuffer(Span<float> target, int targetIndex, int count)
		{
			int num = targetIndex;
			while (count > 0)
			{
				for (int i = 0; i < _channels; i++)
				{
					target[num++] = Utils.ClipValue(_prevPacketBuf[i][_prevPacketStart], ref _hasClipped);
				}
				_prevPacketStart++;
				count--;
			}
			return num - targetIndex;
		}

		private int CopyBuffer(Span<float> target, int targetIndex, int count)
		{
			int num = targetIndex;
			while (count > 0)
			{
				for (int i = 0; i < _channels; i++)
				{
					target[num++] = _prevPacketBuf[i][_prevPacketStart];
				}
				_prevPacketStart++;
				count--;
			}
			return num - targetIndex;
		}

		private bool ReadNextPacket(int bufferedSamples, out long? samplePosition)
		{
			float[][] array = DecodeNextPacket(out var packetStartindex, out var packetValidLength, out var packetTotalLength, out var isEndOfStream, out samplePosition, out var bitsRead, out var bitsRemaining, out var containerOverheadBits);
			_eosFound |= isEndOfStream;
			if (array == null)
			{
				_stats.AddPacket(0, bitsRead, bitsRemaining, containerOverheadBits);
				return false;
			}
			if (samplePosition.HasValue & isEndOfStream)
			{
				long num = _currentPosition + bufferedSamples + packetValidLength - packetStartindex;
				int num2 = (int)(samplePosition.Value - num);
				if (num2 < 0)
				{
					packetValidLength += num2;
				}
			}
			if (_prevPacketEnd > 0)
			{
				OverlapBuffers(_prevPacketBuf, array, _prevPacketStart, _prevPacketStop, packetStartindex, _channels);
				_prevPacketStart = packetStartindex;
			}
			else if (_prevPacketBuf == null)
			{
				_prevPacketStart = packetValidLength;
			}
			_stats.AddPacket(packetValidLength - _prevPacketStart, bitsRead, bitsRemaining, containerOverheadBits);
			_nextPacketBuf = _prevPacketBuf;
			_prevPacketEnd = packetValidLength;
			_prevPacketStop = packetTotalLength;
			_prevPacketBuf = array;
			return true;
		}

		private float[][] DecodeNextPacket(out int packetStartindex, out int packetValidLength, out int packetTotalLength, out bool isEndOfStream, out long? samplePosition, out int bitsRead, out int bitsRemaining, out int containerOverheadBits)
		{
			IPacket packet = null;
			try
			{
				if ((packet = _packetProvider.GetNextPacket()) == null)
				{
					isEndOfStream = true;
				}
				else
				{
					isEndOfStream = packet.IsEndOfStream;
					if (packet.IsResync)
					{
						_hasPosition = false;
					}
					containerOverheadBits = packet.ContainerOverheadBits;
					if (packet.ReadBit())
					{
						bitsRemaining = packet.BitsRemaining + 1;
					}
					else
					{
						IMode mode = _modes[(uint)packet.ReadBits(_modeFieldBits)];
						if (_nextPacketBuf == null)
						{
							_nextPacketBuf = new float[_channels][];
							for (int i = 0; i < _channels; i++)
							{
								_nextPacketBuf[i] = new float[_block1Size];
							}
						}
						if (mode.Decode(packet, _nextPacketBuf, out packetStartindex, out packetValidLength, out packetTotalLength))
						{
							samplePosition = packet.GranulePosition;
							bitsRead = packet.BitsRead;
							bitsRemaining = packet.BitsRemaining;
							return _nextPacketBuf;
						}
						bitsRemaining = packet.BitsRead + packet.BitsRemaining;
					}
				}
				packetStartindex = 0;
				packetValidLength = 0;
				packetTotalLength = 0;
				samplePosition = null;
				bitsRead = 0;
				bitsRemaining = 0;
				containerOverheadBits = 0;
				return null;
			}
			finally
			{
				packet?.Done();
			}
		}

		private static void OverlapBuffers(float[][] previous, float[][] next, int prevStart, int prevLen, int nextStart, int channels)
		{
			while (prevStart < prevLen)
			{
				for (int i = 0; i < channels; i++)
				{
					next[i][nextStart] += previous[i][prevStart];
				}
				prevStart++;
				nextStart++;
			}
		}

		/// <summary>
		/// Seeks the stream by the specified duration.
		/// </summary>
		/// <param name="timePosition">The relative time to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		public void SeekTo(TimeSpan timePosition, SeekOrigin seekOrigin = SeekOrigin.Begin)
		{
			SeekTo((long)((double)SampleRate * timePosition.TotalSeconds), seekOrigin);
		}

		/// <summary>
		/// Seeks the stream by the specified sample count.
		/// </summary>
		/// <param name="samplePosition">The relative sample position to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		public void SeekTo(long samplePosition, SeekOrigin seekOrigin = SeekOrigin.Begin)
		{
			if (_packetProvider == null)
			{
				throw new ObjectDisposedException("StreamDecoder");
			}
			if (!_packetProvider.CanSeek)
			{
				throw new InvalidOperationException("Seek is not supported by the Contracts.IPacketProvider instance.");
			}
			switch (seekOrigin)
			{
			case SeekOrigin.Current:
				samplePosition = SamplePosition - samplePosition;
				break;
			case SeekOrigin.End:
				samplePosition = TotalSamples - samplePosition;
				break;
			default:
				throw new ArgumentOutOfRangeException("seekOrigin");
			case SeekOrigin.Begin:
				break;
			}
			if (samplePosition < 0)
			{
				throw new ArgumentOutOfRangeException("samplePosition");
			}
			int num;
			if (samplePosition == 0L)
			{
				_packetProvider.SeekTo(0L, 0, GetPacketGranules);
				num = 0;
			}
			else
			{
				long num2 = _packetProvider.SeekTo(samplePosition, 1, GetPacketGranules);
				num = (int)(samplePosition - num2);
			}
			ResetDecoder();
			_hasPosition = true;
			if (!ReadNextPacket(0, out var samplePosition2))
			{
				_eosFound = true;
				if (_packetProvider.GetGranuleCount() != samplePosition)
				{
					throw new InvalidOperationException("Could not read pre-roll packet!  Try seeking again prior to reading more samples.");
				}
				_prevPacketStart = _prevPacketStop;
				_currentPosition = samplePosition;
				return;
			}
			if (!ReadNextPacket(0, out samplePosition2))
			{
				ResetDecoder();
				_eosFound = true;
				throw new InvalidOperationException("Could not read pre-roll packet!  Try seeking again prior to reading more samples.");
			}
			_prevPacketStart += num;
			_currentPosition = samplePosition;
		}

		private int GetPacketGranules(IPacket curPacket)
		{
			if (curPacket.IsResync)
			{
				return 0;
			}
			if (curPacket.ReadBit())
			{
				return 0;
			}
			int num = (int)curPacket.ReadBits(_modeFieldBits);
			if (num < 0 || num >= _modes.Length)
			{
				return 0;
			}
			return _modes[num].GetPacketSampleCount(curPacket);
		}

		/// <summary>
		/// Cleans up this instance.
		/// </summary>
		public void Dispose()
		{
			(_packetProvider as IDisposable)?.Dispose();
			_packetProvider = null;
		}
	}
	internal class StreamStats : IStreamStats
	{
		private int _sampleRate;

		private readonly int[] _packetBits = new int[2];

		private readonly int[] _packetSamples = new int[2];

		private int _packetIndex;

		private long _totalSamples;

		private long _audioBits;

		private long _headerBits;

		private long _containerBits;

		private long _wasteBits;

		private object _lock = new object();

		private int _packetCount;

		public int EffectiveBitRate
		{
			get
			{
				long totalSamples;
				long num;
				lock (_lock)
				{
					totalSamples = _totalSamples;
					num = _audioBits + _headerBits + _containerBits + _wasteBits;
				}
				if (totalSamples > 0)
				{
					return (int)((double)num / (double)totalSamples * (double)_sampleRate);
				}
				return 0;
			}
		}

		public int InstantBitRate
		{
			get
			{
				int num;
				int num2;
				lock (_lock)
				{
					num = _packetBits[0] + _packetBits[1];
					num2 = _packetSamples[0] + _packetSamples[1];
				}
				if (num2 > 0)
				{
					return (int)((double)num / (double)num2 * (double)_sampleRate);
				}
				return 0;
			}
		}

		public long ContainerBits => _containerBits;

		public long OverheadBits => _headerBits;

		public long AudioBits => _audioBits;

		public long WasteBits => _wasteBits;

		public int PacketCount => _packetCount;

		public void ResetStats()
		{
			lock (_lock)
			{
				_packetBits[0] = (_packetBits[1] = 0);
				_packetSamples[0] = (_packetSamples[1] = 0);
				_packetIndex = 0;
				_packetCount = 0;
				_audioBits = 0L;
				_totalSamples = 0L;
				_headerBits = 0L;
				_containerBits = 0L;
				_wasteBits = 0L;
			}
		}

		internal void SetSampleRate(int sampleRate)
		{
			lock (_lock)
			{
				_sampleRate = sampleRate;
				ResetStats();
			}
		}

		internal void AddPacket(int samples, int bits, int waste, int container)
		{
			lock (_lock)
			{
				if (samples >= 0)
				{
					_audioBits += bits;
					_wasteBits += waste;
					_containerBits += container;
					_totalSamples += samples;
					_packetBits[_packetIndex] = bits + waste;
					_packetSamples[_packetIndex] = samples;
					if (++_packetIndex == 2)
					{
						_packetIndex = 0;
					}
				}
				else
				{
					_headerBits += bits;
					_wasteBits += waste;
					_containerBits += container;
				}
			}
		}
	}
	internal class TagData : ITagData
	{
		private static IReadOnlyList<string> s_emptyList = new List<string>();

		private Dictionary<string, IReadOnlyList<string>> _tags;

		public IReadOnlyDictionary<string, IReadOnlyList<string>> All => _tags;

		public string EncoderVendor { get; }

		public string Title => GetTagSingle("TITLE");

		public string Version => GetTagSingle("VERSION");

		public string Album => GetTagSingle("ALBUM");

		public string TrackNumber => GetTagSingle("TRACKNUMBER");

		public string Artist => GetTagSingle("ARTIST");

		public IReadOnlyList<string> Performers => GetTagMulti("PERFORMER");

		public string Copyright => GetTagSingle("COPYRIGHT");

		public string License => GetTagSingle("LICENSE");

		public string Organization => GetTagSingle("ORGANIZATION");

		public string Description => GetTagSingle("DESCRIPTION");

		public IReadOnlyList<string> Genres => GetTagMulti("GENRE");

		public IReadOnlyList<string> Dates => GetTagMulti("DATE");

		public IReadOnlyList<string> Locations => GetTagMulti("LOCATION");

		public string Contact => GetTagSingle("CONTACT");

		public string Isrc => GetTagSingle("ISRC");

		public TagData(string vendor, string[] comments)
		{
			EncoderVendor = vendor;
			Dictionary<string, IReadOnlyList<string>> dictionary = new Dictionary<string, IReadOnlyList<string>>();
			for (int i = 0; i < comments.Length; i++)
			{
				string[] array = comments[i].Split(new char[1] { '=' });
				if (array.Length == 1)
				{
					array = new string[2]
					{
						array[0],
						string.Empty
					};
				}
				int num = array[0].IndexOf('[');
				if (num > -1)
				{
					array[1] = array[0].Substring(num + 1, array[0].Length - num - 2).ToUpper(CultureInfo.CurrentCulture) + ": " + array[1];
					array[0] = array[0].Substring(0, num);
				}
				if (dictionary.TryGetValue(array[0].ToUpperInvariant(), out var value))
				{
					((List<string>)value).Add(array[1]);
					continue;
				}
				dictionary.Add(array[0].ToUpperInvariant(), new List<string> { array[1] });
			}
			_tags = dictionary;
		}

		public string GetTagSingle(string key, bool concatenate = false)
		{
			IReadOnlyList<string> tagMulti = GetTagMulti(key);
			if (tagMulti.Count > 0)
			{
				if (concatenate)
				{
					return string.Join(Environment.NewLine, tagMulti.ToArray());
				}
				return tagMulti[tagMulti.Count - 1];
			}
			return string.Empty;
		}

		public IReadOnlyList<string> GetTagMulti(string key)
		{
			if (_tags.TryGetValue(key.ToUpperInvariant(), out var value))
			{
				return value;
			}
			return s_emptyList;
		}
	}
	internal static class Utils
	{
		internal static int ilog(int x)
		{
			int num = 0;
			while (x > 0)
			{
				num++;
				x >>= 1;
			}
			return num;
		}

		internal static uint BitReverse(uint n)
		{
			return BitReverse(n, 32);
		}

		internal static uint BitReverse(uint n, int bits)
		{
			n = ((n & 0xAAAAAAAAu) >> 1) | ((n & 0x55555555) << 1);
			n = ((n & 0xCCCCCCCCu) >> 2) | ((n & 0x33333333) << 2);
			n = ((n & 0xF0F0F0F0u) >> 4) | ((n & 0xF0F0F0F) << 4);
			n = ((n & 0xFF00FF00u) >> 8) | ((n & 0xFF00FF) << 8);
			return ((n >> 16) | (n << 16)) >> 32 - bits;
		}

		internal static float ClipValue(float value, ref bool clipped)
		{
			if (value > MathF.PI * 113f / 355f)
			{
				clipped = true;
				return MathF.PI * 113f / 355f;
			}
			if (value < MathF.PI * -113f / 355f)
			{
				clipped = true;
				return MathF.PI * -113f / 355f;
			}
			return value;
		}

		internal static float ConvertFromVorbisFloat32(uint bits)
		{
			int num = (int)bits >> 31;
			double y = (int)(((bits & 0x7FE00000) >> 21) - 788);
			return (float)(((bits & 0x1FFFFF) ^ num) + (num & 1)) * (float)Math.Pow(2.0, y);
		}
	}
	/// <summary>
	/// Implements an easy to use wrapper around <see cref="T:NVorbis.Contracts.IContainerReader" /> and <see cref="T:NVorbis.Contracts.IStreamDecoder" />.
	/// </summary>
	public sealed class VorbisReader : IVorbisReader, IDisposable
	{
		private readonly List<IStreamDecoder> _decoders;

		private readonly NVorbis.Contracts.IContainerReader _containerReader;

		private readonly bool _closeOnDispose;

		private IStreamDecoder _streamDecoder;

		internal static Func<Stream, bool, NVorbis.Contracts.IContainerReader> CreateContainerReader { get; set; } = (Stream s, bool cod) => new ContainerReader(s, cod);

		internal static Func<NVorbis.Contracts.IPacketProvider, IStreamDecoder> CreateStreamDecoder { get; set; } = (NVorbis.Contracts.IPacketProvider pp) => new StreamDecoder(pp, new Factory());

		/// <summary>
		/// Gets the list of <see cref="T:NVorbis.Contracts.IStreamDecoder" /> instances associated with the loaded file / container.
		/// </summary>
		public IReadOnlyList<IStreamDecoder> Streams => _decoders;

		/// <summary>
		/// Gets the number of channels in the stream.
		/// </summary>
		public int Channels => _streamDecoder.Channels;

		/// <summary>
		/// Gets the sample rate of the stream.
		/// </summary>
		public int SampleRate => _streamDecoder.SampleRate;

		/// <summary>
		/// Gets the upper bitrate limit for the stream, if specified.
		/// </summary>
		public int UpperBitrate => _streamDecoder.UpperBitrate;

		/// <summary>
		/// Gets the nominal bitrate of the stream, if specified.  May be calculated from <see cref="P:NVorbis.VorbisReader.LowerBitrate" /> and <see cref="P:NVorbis.VorbisReader.UpperBitrate" />.
		/// </summary>
		public int NominalBitrate => _streamDecoder.NominalBitrate;

		/// <summary>
		/// Gets the lower bitrate limit for the stream, if specified.
		/// </summary>
		public int LowerBitrate => _streamDecoder.LowerBitrate;

		/// <summary>
		/// Gets the tag data from the stream's header.
		/// </summary>
		public ITagData Tags => _streamDecoder.Tags;

		/// <summary>
		/// Gets the encoder's vendor string for the current selected Vorbis stream
		/// </summary>
		[Obsolete("Use .Tags.EncoderVendor instead.")]
		public string Vendor => _streamDecoder.Tags.EncoderVendor;

		/// <summary>
		/// Gets the comments in the current selected Vorbis stream
		/// </summary>
		[Obsolete("Use .Tags.All instead.")]
		public string[] Comments => _streamDecoder.Tags.All.SelectMany((KeyValuePair<string, IReadOnlyList<string>> k) => k.Value, (KeyValuePair<string, IReadOnlyList<string>> kvp, string Item) => kvp.Key + "=" + Item).ToArray();

		/// <summary>
		/// Gets whether the previous short sample count was due to a parameter change in the stream.
		/// </summary>
		[Obsolete("No longer supported.  Will receive a new stream when parameters change.", true)]
		public bool IsParameterChange
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Gets the number of bits read that are related to framing and transport alone.
		/// </summary>
		public long ContainerOverheadBits => _containerReader?.ContainerBits ?? 0;

		/// <summary>
		/// Gets the number of bits skipped in the container due to framing, ignored streams, or sync loss.
		/// </summary>
		public long ContainerWasteBits => _containerReader?.WasteBits ?? 0;

		/// <summary>
		/// Gets the currently-selected stream's index.
		/// </summary>
		public int StreamIndex => _decoders.IndexOf(_streamDecoder);

		/// <summary>
		/// Returns the number of logical streams found so far in the physical container.
		/// </summary>
		[Obsolete("Use .Streams.Count instead.")]
		public int StreamCount => _decoders.Count;

		/// <summary>
		/// Gets or Sets the current timestamp of the decoder.  Is the timestamp before the next sample to be decoded.
		/// </summary>
		[Obsolete("Use VorbisReader.TimePosition instead.")]
		public TimeSpan DecodedTime
		{
			get
			{
				return _streamDecoder.TimePosition;
			}
			set
			{
				TimePosition = value;
			}
		}

		/// <summary>
		/// Gets or Sets the current position of the next sample to be decoded.
		/// </summary>
		[Obsolete("Use VorbisReader.SamplePosition instead.")]
		public long DecodedPosition
		{
			get
			{
				return _streamDecoder.SamplePosition;
			}
			set
			{
				SamplePosition = value;
			}
		}

		/// <summary>
		/// Gets the total duration of the decoded stream.
		/// </summary>
		public TimeSpan TotalTime => _streamDecoder.TotalTime;

		/// <summary>
		/// Gets the total number of samples in the decoded stream.
		/// </summary>
		public long TotalSamples => _streamDecoder.TotalSamples;

		/// <summary>
		/// Gets or sets the current time position of the stream.
		/// </summary>
		public TimeSpan TimePosition
		{
			get
			{
				return _streamDecoder.TimePosition;
			}
			set
			{
				_streamDecoder.TimePosition = value;
			}
		}

		/// <summary>
		/// Gets or sets the current sample position of the stream.
		/// </summary>
		public long SamplePosition
		{
			get
			{
				return _streamDecoder.SamplePosition;
			}
			set
			{
				_streamDecoder.SamplePosition = value;
			}
		}

		/// <summary>
		/// Gets whether the current stream has ended.
		/// </summary>
		public bool IsEndOfStream => _streamDecoder.IsEndOfStream;

		/// <summary>
		/// Gets or sets whether to clip samples returned by <see cref="M:NVorbis.VorbisReader.ReadSamples(System.Single[],System.Int32,System.Int32)" />.
		/// </summary>
		public bool ClipSamples
		{
			get
			{
				return _streamDecoder.ClipSamples;
			}
			set
			{
				_streamDecoder.ClipSamples = value;
			}
		}

		/// <summary>
		/// Gets whether <see cref="M:NVorbis.VorbisReader.ReadSamples(System.Single[],System.Int32,System.Int32)" /> has returned any clipped samples.
		/// </summary>
		public bool HasClipped => _streamDecoder.HasClipped;

		/// <summary>
		/// Gets the <see cref="T:NVorbis.Contracts.IStreamStats" /> instance for this stream.
		/// </summary>
		public IStreamStats StreamStats => _streamDecoder.Stats;

		/// <summary>
		/// Gtes stats from each decoder stream available.
		/// </summary>
		[Obsolete("Use Streams[*].Stats instead.", true)]
		public IVorbisStreamStatus[] Stats
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Raised when a new stream has been encountered in the file or container.
		/// </summary>
		public event EventHandler<NewStreamEventArgs> NewStream;

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.VorbisReader" /> reading from the specified file.
		/// </summary>
		/// <param name="fileName">The file to read from.</param>
		public VorbisReader(string fileName)
			: this(File.OpenRead(fileName))
		{
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.VorbisReader" /> reading from the specified stream, optionally taking ownership of it.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to read from.</param>
		/// <param name="closeOnDispose"><see langword="true" /> to take ownership and clean up the instance when disposed, otherwise <see langword="false" />.</param>
		public VorbisReader(Stream stream, bool closeOnDispose = true)
		{
			_decoders = new List<IStreamDecoder>();
			NVorbis.Contracts.IContainerReader containerReader = CreateContainerReader(stream, closeOnDispose);
			containerReader.NewStreamCallback = ProcessNewStream;
			if (!containerReader.TryInit() || _decoders.Count == 0)
			{
				containerReader.NewStreamCallback = null;
				containerReader.Dispose();
				if (closeOnDispose)
				{
					stream.Dispose();
				}
				throw new ArgumentException("Could not load the specified container!", "containerReader");
			}
			_closeOnDispose = closeOnDispose;
			_containerReader = containerReader;
			_streamDecoder = _decoders[0];
		}

		[Obsolete("Use \"new StreamDecoder(Contracts.IPacketProvider)\" and the container's NewStreamCallback or Streams property instead.", true)]
		public VorbisReader(NVorbis.Contracts.IContainerReader containerReader)
		{
			throw new NotSupportedException();
		}

		[Obsolete("Use \"new StreamDecoder(Contracts.IPacketProvider)\" instead.", true)]
		public VorbisReader(NVorbis.Contracts.IPacketProvider packetProvider)
		{
			throw new NotSupportedException();
		}

		private bool ProcessNewStream(NVorbis.Contracts.IPacketProvider packetProvider)
		{
			IStreamDecoder streamDecoder = CreateStreamDecoder(packetProvider);
			streamDecoder.ClipSamples = true;
			NewStreamEventArgs e = new NewStreamEventArgs(streamDecoder);
			NewStream?.Invoke(this, e);
			if (!e.IgnoreStream)
			{
				_decoders.Add(streamDecoder);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Cleans up this instance.
		/// </summary>
		public void Dispose()
		{
			if (_decoders != null)
			{
				foreach (IStreamDecoder decoder in _decoders)
				{
					decoder.Dispose();
				}
				_decoders.Clear();
			}
			if (_containerReader != null)
			{
				_containerReader.NewStreamCallback = null;
				if (_closeOnDispose)
				{
					_containerReader.Dispose();
				}
			}
		}

		/// <summary>
		/// Searches for the next stream in a concatenated file.  Will raise <see cref="E:NVorbis.VorbisReader.NewStream" /> for the found stream, and will add it to <see cref="P:NVorbis.VorbisReader.Streams" /> if not marked as ignored.
		/// </summary>
		/// <returns><see langword="true" /> if a new stream was found, otherwise <see langword="false" />.</returns>
		public bool FindNextStream()
		{
			if (_containerReader == null)
			{
				return false;
			}
			return _containerReader.FindNextStream();
		}

		/// <summary>
		/// Switches to an alternate logical stream.
		/// </summary>
		/// <param name="index">The logical stream index to switch to</param>
		/// <returns><see langword="true" /> if the properties of the logical stream differ from those of the one previously being decoded. Otherwise, <see langword="false" />.</returns>
		public bool SwitchStreams(int index)
		{
			if (index < 0 || index >= _decoders.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			IStreamDecoder streamDecoder = _decoders[index];
			IStreamDecoder streamDecoder2 = _streamDecoder;
			if (streamDecoder == streamDecoder2)
			{
				return false;
			}
			streamDecoder.ClipSamples = streamDecoder2.ClipSamples;
			_streamDecoder = streamDecoder;
			if (streamDecoder.Channels == streamDecoder2.Channels)
			{
				return streamDecoder.SampleRate != streamDecoder2.SampleRate;
			}
			return true;
		}

		/// <summary>
		/// Seeks the stream by the specified duration.
		/// </summary>
		/// <param name="timePosition">The relative time to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		public void SeekTo(TimeSpan timePosition, SeekOrigin seekOrigin = SeekOrigin.Begin)
		{
			_streamDecoder.SeekTo(timePosition, seekOrigin);
		}

		/// <summary>
		/// Seeks the stream by the specified sample count.
		/// </summary>
		/// <param name="samplePosition">The relative sample position to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		public void SeekTo(long samplePosition, SeekOrigin seekOrigin = SeekOrigin.Begin)
		{
			_streamDecoder.SeekTo(samplePosition, seekOrigin);
		}

		/// <summary>
		/// Reads samples into the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer to read the samples into.</param>
		/// <param name="offset">The index to start reading samples into the buffer.</param>
		/// <param name="count">The number of samples that should be read into the buffer.</param>
		/// <returns>The number of floats read into the buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the buffer is too small or <paramref name="offset" /> is less than zero.</exception>
		/// <remarks>The data populated into <paramref name="buffer" /> is interleaved by channel in normal PCM fashion: Left, Right, Left, Right, Left, Right</remarks>
		public int ReadSamples(float[] buffer, int offset, int count)
		{
			count -= count % _streamDecoder.Channels;
			if (count > 0)
			{
				return _streamDecoder.Read(buffer, offset, count);
			}
			return 0;
		}

		/// <summary>
		/// Reads samples into the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer to read the samples into.</param>
		/// <returns>The number of floats read into the buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the buffer is too small.</exception>
		/// <remarks>The data populated into <paramref name="buffer" /> is interleaved by channel in normal PCM fashion: Left, Right, Left, Right, Left, Right</remarks>
		public int ReadSamples(Span<float> buffer)
		{
			int count = buffer.Length - buffer.Length % _streamDecoder.Channels;
			if (!buffer.IsEmpty)
			{
				return _streamDecoder.Read(buffer, 0, count);
			}
			return 0;
		}

		/// <summary>
		/// Acknowledges a parameter change as signalled by <see cref="M:NVorbis.VorbisReader.ReadSamples(System.Single[],System.Int32,System.Int32)" />.
		/// </summary>
		[Obsolete("No longer needed.", true)]
		public void ClearParameterChange()
		{
			throw new NotSupportedException();
		}
	}
}
namespace NVorbis.Ogg
{
	/// <summary>
	/// Implements <see cref="T:NVorbis.Contracts.IContainerReader" /> for Ogg format files for low memory cost.
	/// </summary>
	public sealed class ContainerReader : NVorbis.Contracts.IContainerReader, IDisposable
	{
		private IPageReader _reader;

		private List<WeakReference<NVorbis.Contracts.IPacketProvider>> _packetProviders;

		private bool _foundStream;

		internal static Func<Stream, bool, Func<NVorbis.Contracts.IPacketProvider, bool>, IPageReader> CreatePageReader { get; set; } = (Stream s, bool cod, Func<NVorbis.Contracts.IPacketProvider, bool> cb) => new PageReader(s, cod, cb);

		internal static Func<Stream, bool, Func<NVorbis.Contracts.IPacketProvider, bool>, IPageReader> CreateForwardOnlyPageReader { get; set; } = (Stream s, bool cod, Func<NVorbis.Contracts.IPacketProvider, bool> cb) => new ForwardOnlyPageReader(s, cod, cb);

		/// <summary>
		/// Gets or sets the callback to invoke when a new stream is encountered in the container.
		/// </summary>
		public NewStreamHandler NewStreamCallback { get; set; }

		/// <summary>
		/// Gets whether the underlying stream can seek.
		/// </summary>
		public bool CanSeek { get; }

		/// <summary>
		/// Gets the number of bits in the container that are not associated with a logical stream.
		/// </summary>
		public long WasteBits => _reader.WasteBits;

		/// <summary>
		/// Gets the number of bits in the container that are strictly for framing of logical streams.
		/// </summary>
		public long ContainerBits => _reader.ContainerBits;

		/// <summary>
		/// Returns a list of streams available from this container.
		/// </summary>
		public IReadOnlyList<NVorbis.Contracts.IPacketProvider> GetStreams()
		{
			List<NVorbis.Contracts.IPacketProvider> list = new List<NVorbis.Contracts.IPacketProvider>(_packetProviders.Count);
			for (int i = 0; i < _packetProviders.Count; i++)
			{
				if (_packetProviders[i].TryGetTarget(out var target))
				{
					list.Add(target);
					continue;
				}
				list.RemoveAt(i);
				i--;
			}
			return list;
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.Ogg.ContainerReader" />.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to read.</param>
		/// <param name="closeOnDispose"><c>True</c> to close the stream when disposed, otherwise <c>false</c>.</param>
		/// <exception cref="T:System.ArgumentException"><paramref name="stream" />'s <see cref="P:System.IO.Stream.CanSeek" /> is <c>False</c>.</exception>
		public ContainerReader(Stream stream, bool closeOnDispose)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			_packetProviders = new List<WeakReference<NVorbis.Contracts.IPacketProvider>>();
			if (stream.CanSeek)
			{
				_reader = CreatePageReader(stream, closeOnDispose, ProcessNewStream);
				CanSeek = true;
			}
			else
			{
				_reader = CreateForwardOnlyPageReader(stream, closeOnDispose, ProcessNewStream);
			}
		}

		/// <summary>
		/// Attempts to initialize the container.
		/// </summary>
		/// <returns><see langword="true" /> if successful, otherwise <see langword="false" />.</returns>
		public bool TryInit()
		{
			return FindNextStream();
		}

		/// <summary>
		/// Finds the next new stream in the container.
		/// </summary>
		/// <returns><c>True</c> if a new stream was found, otherwise <c>False</c>.</returns>
		public bool FindNextStream()
		{
			_reader.Lock();
			try
			{
				_foundStream = false;
				while (_reader.ReadNextPage())
				{
					if (_foundStream)
					{
						return true;
					}
				}
				return false;
			}
			finally
			{
				_reader.Release();
			}
		}

		private bool ProcessNewStream(NVorbis.Contracts.IPacketProvider packetProvider)
		{
			bool flag = _reader.Release();
			try
			{
				NewStreamHandler newStreamCallback = NewStreamCallback;
				if (newStreamCallback == null || newStreamCallback(packetProvider))
				{
					_packetProviders.Add(new WeakReference<NVorbis.Contracts.IPacketProvider>(packetProvider));
					_foundStream = true;
					return true;
				}
				return false;
			}
			finally
			{
				if (flag)
				{
					_reader.Lock();
				}
			}
		}

		/// <summary>
		/// Cleans up
		/// </summary>
		public void Dispose()
		{
			_reader?.Dispose();
			_reader = null;
		}
	}
	internal class Crc : ICrc
	{
		private const uint CRC32_POLY = 79764919u;

		private static readonly uint[] s_crcTable;

		private uint _crc;

		static Crc()
		{
			s_crcTable = new uint[256];
			for (uint num = 0u; num < 256; num++)
			{
				uint num2 = num << 24;
				for (int i = 0; i < 8; i++)
				{
					num2 = (num2 << 1) ^ (uint)((num2 >= 2147483648u) ? 79764919 : 0);
				}
				s_crcTable[num] = num2;
			}
		}

		public Crc()
		{
			Reset();
		}

		public void Reset()
		{
			_crc = 0u;
		}

		public void Update(int nextVal)
		{
			_crc = (_crc << 8) ^ s_crcTable[nextVal ^ (_crc >> 24)];
		}

		public bool Test(uint checkCrc)
		{
			return _crc == checkCrc;
		}
	}
	internal class ForwardOnlyPacketProvider : DataPacket, IForwardOnlyPacketProvider, NVorbis.Contracts.IPacketProvider
	{
		private int _lastSeqNo;

		private readonly Queue<(byte[] buf, bool isResync)> _pageQueue = new Queue<(byte[], bool)>();

		private readonly IPageReader _reader;

		private byte[] _pageBuf;

		private int _packetIndex;

		private bool _isEndOfStream;

		private int _dataStart;

		private bool _lastWasPeek;

		private Memory<byte> _packetBuf;

		private int _dataIndex;

		public bool CanSeek => false;

		public int StreamSerial { get; }

		protected override int TotalBits => _packetBuf.Length * 8;

		public ForwardOnlyPacketProvider(IPageReader reader, int streamSerial)
		{
			_reader = reader;
			StreamSerial = streamSerial;
			_packetIndex = int.MaxValue;
		}

		public bool AddPage(byte[] buf, bool isResync)
		{
			if ((buf[5] & 2) != 0)
			{
				if (_isEndOfStream)
				{
					return false;
				}
				isResync = true;
				_lastSeqNo = BitConverter.ToInt32(buf, 18);
			}
			else
			{
				int num = BitConverter.ToInt32(buf, 18);
				isResync |= num != _lastSeqNo + 1;
				_lastSeqNo = num;
			}
			int num2 = 0;
			for (int i = 0; i < buf[26]; i++)
			{
				num2 += buf[27 + i];
			}
			if (num2 == 0)
			{
				return false;
			}
			_pageQueue.Enqueue((buf, isResync));
			return true;
		}

		public void SetEndOfStream()
		{
			_isEndOfStream = true;
		}

		public IPacket GetNextPacket()
		{
			if (_packetBuf.Length > 0)
			{
				if (!_lastWasPeek)
				{
					throw new InvalidOperationException("Must call Done() on previous packet first.");
				}
				_lastWasPeek = false;
				return this;
			}
			_lastWasPeek = false;
			if (GetPacket())
			{
				return this;
			}
			return null;
		}

		public IPacket PeekNextPacket()
		{
			if (_packetBuf.Length > 0)
			{
				if (!_lastWasPeek)
				{
					throw new InvalidOperationException("Must call Done() on previous packet first.");
				}
				return this;
			}
			_lastWasPeek = true;
			if (GetPacket())
			{
				return this;
			}
			return null;
		}

		private bool GetPacket()
		{
			byte[] pageBuf;
			bool isResync;
			int packetIndex;
			bool isContinuation;
			bool isContinued;
			int dataStart;
			if (_pageBuf != null && _packetIndex < 27 + _pageBuf[26])
			{
				pageBuf = _pageBuf;
				isResync = false;
				dataStart = _dataStart;
				packetIndex = _packetIndex;
				isContinuation = false;
				isContinued = pageBuf[26 + pageBuf[26]] == byte.MaxValue;
			}
			else if (!ReadNextPage(out pageBuf, out isResync, out dataStart, out packetIndex, out isContinuation, out isContinued))
			{
				return false;
			}
			int num = dataStart;
			bool flag = packetIndex == 27;
			if (isContinuation && flag)
			{
				isResync = true;
				num += GetPacketLength(pageBuf, ref packetIndex);
				if (packetIndex == 27 + pageBuf[26])
				{
					return GetPacket();
				}
			}
			if (!flag)
			{
				num = 0;
			}
			int packetLength = GetPacketLength(pageBuf, ref packetIndex);
			Memory<byte> memory = new Memory<byte>(pageBuf, dataStart, packetLength);
			dataStart += packetLength;
			bool flag2 = packetIndex == 27 + pageBuf[26];
			if (isContinued)
			{
				if (flag2)
				{
					flag2 = false;
				}
				else
				{
					int packetIndex2 = packetIndex;
					GetPacketLength(pageBuf, ref packetIndex2);
					flag2 = packetIndex2 == 27 + pageBuf[26];
				}
			}
			bool flag3 = false;
			long? granulePosition = null;
			if (flag2)
			{
				granulePosition = BitConverter.ToInt64(pageBuf, 6);
				if ((pageBuf[5] & 4) != 0 || (_isEndOfStream && _pageQueue.Count == 0))
				{
					flag3 = true;
				}
			}
			else
			{
				while (isContinued && packetIndex == 27 + pageBuf[26] && ((ReadNextPage(out pageBuf, out isResync, out dataStart, out packetIndex, out isContinuation, out isContinued) && !isResync) & isContinuation))
				{
					num += 27 + pageBuf[26];
					Memory<byte> memory2 = memory;
					int packetLength2 = GetPacketLength(pageBuf, ref packetIndex);
					memory = new Memory<byte>(new byte[memory2.Length + packetLength2]);
					memory2.CopyTo(memory);
					new Memory<byte>(pageBuf, dataStart, packetLength2).CopyTo(memory.Slice(memory2.Length));
					dataStart += packetLength2;
				}
			}
			IsResync = isResync;
			GranulePosition = granulePosition;
			IsEndOfStream = flag3;
			ContainerOverheadBits = num * 8;
			_pageBuf = pageBuf;
			_dataStart = dataStart;
			_packetIndex = packetIndex;
			_packetBuf = memory;
			_isEndOfStream |= flag3;
			Reset();
			return true;
		}

		private bool ReadNextPage(out byte[] pageBuf, out bool isResync, out int dataStart, out int packetIndex, out bool isContinuation, out bool isContinued)
		{
			while (_pageQueue.Count == 0)
			{
				if (_isEndOfStream || !_reader.ReadNextPage())
				{
					pageBuf = null;
					isResync = false;
					dataStart = 0;
					packetIndex = 0;
					isContinuation = false;
					isContinued = false;
					return false;
				}
			}
			(byte[], bool) tuple = _pageQueue.Dequeue();
			pageBuf = tuple.Item1;
			isResync = tuple.Item2;
			dataStart = pageBuf[26] + 27;
			packetIndex = 27;
			isContinuation = (pageBuf[5] & 1) != 0;
			isContinued = pageBuf[26 + pageBuf[26]] == byte.MaxValue;
			return true;
		}

		private int GetPacketLength(byte[] pageBuf, ref int packetIndex)
		{
			int num = 0;
			while (pageBuf[packetIndex] == byte.MaxValue && packetIndex < pageBuf[26] + 27)
			{
				num += pageBuf[packetIndex];
				packetIndex++;
			}
			if (packetIndex < pageBuf[26] + 27)
			{
				num += pageBuf[packetIndex];
				packetIndex++;
			}
			return num;
		}

		protected override int ReadNextByte()
		{
			if (_dataIndex < _packetBuf.Length)
			{
				return _packetBuf.Span[_dataIndex++];
			}
			return -1;
		}

		public override void Reset()
		{
			_dataIndex = 0;
			base.Reset();
		}

		public override void Done()
		{
			_packetBuf = Memory<byte>.Empty;
			base.Done();
		}

		long NVorbis.Contracts.IPacketProvider.GetGranuleCount()
		{
			throw new NotSupportedException();
		}

		long NVorbis.Contracts.IPacketProvider.SeekTo(long granulePos, int preRoll, GetPacketGranuleCount getPacketGranuleCount)
		{
			throw new NotSupportedException();
		}
	}
	internal class ForwardOnlyPageReader : PageReaderBase
	{
		private readonly Dictionary<int, IForwardOnlyPacketProvider> _packetProviders = new Dictionary<int, IForwardOnlyPacketProvider>();

		private readonly Func<NVorbis.Contracts.IPacketProvider, bool> _newStreamCallback;

		internal static Func<IPageReader, int, IForwardOnlyPacketProvider> CreatePacketProvider { get; set; } = (IPageReader pr, int ss) => new ForwardOnlyPacketProvider(pr, ss);

		public ForwardOnlyPageReader(Stream stream, bool closeOnDispose, Func<NVorbis.Contracts.IPacketProvider, bool> newStreamCallback)
			: base(stream, closeOnDispose)
		{
			_newStreamCallback = newStreamCallback;
		}

		protected override bool AddPage(int streamSerial, byte[] pageBuf, bool isResync)
		{
			if (_packetProviders.TryGetValue(streamSerial, out var value))
			{
				if (value.AddPage(pageBuf, isResync))
				{
					if ((pageBuf[5] & 4) != 0)
					{
						value.SetEndOfStream();
						_packetProviders.Remove(streamSerial);
					}
					return true;
				}
				return false;
			}
			value = CreatePacketProvider(this, streamSerial);
			if (value.AddPage(pageBuf, isResync))
			{
				_packetProviders.Add(streamSerial, value);
				if (_newStreamCallback(value))
				{
					return true;
				}
				_packetProviders.Remove(streamSerial);
			}
			return false;
		}

		protected override void SetEndOfStreams()
		{
			foreach (KeyValuePair<int, IForwardOnlyPacketProvider> packetProvider in _packetProviders)
			{
				packetProvider.Value.SetEndOfStream();
			}
			_packetProviders.Clear();
		}

		public override bool ReadPageAt(long offset)
		{
			throw new NotSupportedException();
		}
	}
	internal class Packet : DataPacket
	{
		private IReadOnlyList<int> _dataParts;

		private IPacketReader _packetReader;

		private int _dataCount;

		private Memory<byte> _data;

		private int _dataIndex;

		private int _dataOfs;

		protected override int TotalBits => (_dataCount + _data.Length) * 8;

		internal Packet(IReadOnlyList<int> dataParts, IPacketReader packetReader, Memory<byte> initialData)
		{
			_dataParts = dataParts;
			_packetReader = packetReader;
			_data = initialData;
		}

		protected override int ReadNextByte()
		{
			if (_dataIndex == _dataParts.Count)
			{
				return -1;
			}
			byte result = _data.Span[_dataOfs];
			if (++_dataOfs == _data.Length)
			{
				_dataOfs = 0;
				_dataCount += _data.Length;
				if (++_dataIndex < _dataParts.Count)
				{
					_data = _packetReader.GetPacketData(_dataParts[_dataIndex]);
					return result;
				}
				_data = Memory<byte>.Empty;
			}
			return result;
		}

		public override void Reset()
		{
			_dataIndex = 0;
			_dataOfs = 0;
			if (_dataParts.Count > 0)
			{
				_data = _packetReader.GetPacketData(_dataParts[0]);
			}
			base.Reset();
		}

		public override void Done()
		{
			_packetReader?.InvalidatePacketCache(this);
			base.Done();
		}
	}
	internal class PacketProvider : NVorbis.Contracts.IPacketProvider, IPacketReader
	{
		private IStreamPageReader _reader;

		private int _pageIndex;

		private int _packetIndex;

		private int _lastPacketPageIndex;

		private int _lastPacketPacketIndex;

		private Packet _lastPacket;

		private int _nextPacketPageIndex;

		private int _nextPacketPacketIndex;

		public bool CanSeek => true;

		public int StreamSerial { get; }

		internal PacketProvider(IStreamPageReader reader, int streamSerial)
		{
			_reader = reader ?? throw new ArgumentNullException("reader");
			StreamSerial = streamSerial;
		}

		public long GetGranuleCount()
		{
			if (_reader == null)
			{
				throw new ObjectDisposedException("PacketProvider");
			}
			if (!_reader.HasAllPages)
			{
				_reader.GetPage(int.MaxValue, out var _, out var _, out var _, out var _, out var _, out var _);
			}
			return _reader.MaxGranulePosition.Value;
		}

		public IPacket GetNextPacket()
		{
			return GetNextPacket(ref _pageIndex, ref _packetIndex);
		}

		public IPacket PeekNextPacket()
		{
			int pageIndex = _pageIndex;
			int packetIndex = _packetIndex;
			return GetNextPacket(ref pageIndex, ref packetIndex);
		}

		public long SeekTo(long granulePos, int preRoll, GetPacketGranuleCount getPacketGranuleCount)
		{
			if (_reader == null)
			{
				throw new ObjectDisposedException("PacketProvider");
			}
			int pageIndex = _reader.FindPage(granulePos);
			int packetIndex = FindPacket(pageIndex, preRoll, ref granulePos, getPacketGranuleCount);
			if (!NormalizePacketIndex(ref pageIndex, ref packetIndex))
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			_lastPacket = null;
			_pageIndex = pageIndex;
			_packetIndex = packetIndex;
			return granulePos;
		}

		private (long lastPageGranulePos, int lastPagePacketLength, int firstRealPacket) GetPreviousPageInfo(int pageIndex, GetPacketGranuleCount getPacketGranuleCount)
		{
			if (pageIndex > 0)
			{
				if (_reader.GetPage(pageIndex - 1, out var granulePos, out var _, out var _, out var isContinued, out var packetCount, out var _))
				{
					int item;
					if (pageIndex > _reader.FirstDataPageIndex)
					{
						pageIndex--;
						int packetIndex = packetCount - 1;
						Packet packet = CreatePacket(ref pageIndex, ref packetIndex, advance: false, 0L, isResync: false, isContinued, packetCount, 0);
						if (packet == null)
						{
							throw new InvalidDataException("Could not find end of continuation!");
						}
						item = getPacketGranuleCount(packet);
					}
					else
					{
						item = 0;
					}
					return (lastPageGranulePos: granulePos, lastPagePacketLength: item, firstRealPacket: isContinued ? 1 : 0);
				}
				throw new InvalidDataException("Could not get preceding page?!");
			}
			return (lastPageGranulePos: 0L, lastPagePacketLength: 0, firstRealPacket: 0);
		}

		private (long[] gps, long endGP) GetTargetPageInfo(int pageIndex, int firstRealPacket, int lastPagePacketLength, GetPacketGranuleCount getPacketGranuleCount)
		{
			if (!_reader.GetPage(pageIndex, out var granulePos, out var isResync, out var _, out var isContinued, out var packetCount, out var _))
			{
				throw new InvalidDataException("Could not get found page?!");
			}
			if (isContinued)
			{
				packetCount--;
			}
			long[] array = new long[packetCount];
			long num = granulePos;
			for (int packetIndex = packetCount - 1; packetIndex >= firstRealPacket; packetIndex--)
			{
				array[packetIndex] = num;
				Packet packet = CreatePacket(ref pageIndex, ref packetIndex, advance: false, granulePos, (packetIndex == 0) & isResync, isContinued, packetCount, 0);
				if (packet == null)
				{
					throw new InvalidDataException("Could not find end of continuation!");
				}
				num -= getPacketGranuleCount(packet);
			}
			if (firstRealPacket == 1)
			{
				array[0] = num;
				num -= lastPagePacketLength;
			}
			return (gps: array, endGP: num);
		}

		private int FindPacket(int pageIndex, long[] gps, long endGP, long lastPageGranulePos, int lastPagePacketLength, ref long granulePos)
		{
			if (endGP != lastPageGranulePos)
			{
				long num = endGP - lastPageGranulePos;
				if (GetIsVorbisBugDiff(num))
				{
					if (num > 0)
					{
						if (granulePos <= endGP)
						{
							granulePos = endGP - lastPagePacketLength;
							return -1;
						}
					}
					else
					{
						for (int i = 0; i < gps.Length; i++)
						{
							gps[i] -= num;
						}
					}
				}
				else if (pageIndex > _reader.FirstDataPageIndex)
				{
					throw new InvalidDataException($"GranulePos mismatch: Page {pageIndex}, expected {lastPageGranulePos}, calculated {endGP}");
				}
			}
			for (int j = 0; j < gps.Length; j++)
			{
				if (gps[j] >= granulePos)
				{
					if (j == 0)
					{
						granulePos = endGP;
					}
					else
					{
						granulePos = gps[j - 1];
					}
					return j;
				}
			}
			throw new InvalidDataException("Could not find seek packet?!");
		}

		private int FindPacket(int pageIndex, int preRoll, ref long granulePos, GetPacketGranuleCount getPacketGranuleCount)
		{
			(long lastPageGranulePos, int lastPagePacketLength, int firstRealPacket) previousPageInfo = GetPreviousPageInfo(pageIndex, getPacketGranuleCount);
			long item = previousPageInfo.lastPageGranulePos;
			int item2 = previousPageInfo.lastPagePacketLength;
			int item3 = previousPageInfo.firstRealPacket;
			(long[] gps, long endGP) targetPageInfo = GetTargetPageInfo(pageIndex, item3, item2, getPacketGranuleCount);
			long[] item4 = targetPageInfo.gps;
			long item5 = targetPageInfo.endGP;
			int num = FindPacket(pageIndex, item4, item5, item, item2, ref granulePos);
			if (item5 > 0 || num > 1)
			{
				num -= preRoll;
			}
			return num;
		}

		private bool GetIsVorbisBugDiff(long diff)
		{
			diff = Math.Abs(diff);
			long num = diff;
			int num2 = 0;
			while (num > 0 && (num & 1) == 0L)
			{
				num2++;
				num >>= 1;
			}
			int num3 = num2;
			while ((num & 1) == 1)
			{
				num3++;
				num >>= 1;
			}
			if (num == 0L)
			{
				return diff == (1 << num3) - (1 << num2);
			}
			return false;
		}

		private bool NormalizePacketIndex(ref int pageIndex, ref int packetIndex)
		{
			if (!_reader.GetPage(pageIndex, out var granulePos, out var isResync, out var isContinuation, out var _, out var _, out var pageOverhead))
			{
				return false;
			}
			int num = pageIndex;
			int i;
			int packetCount2;
			bool flag;
			for (i = packetIndex; i < (isContinuation ? 1 : 0); i += packetCount2 - (flag ? 1 : 0))
			{
				if (isContinuation & isResync)
				{
					return false;
				}
				flag = isContinuation;
				if (!_reader.GetPage(--num, out granulePos, out isResync, out isContinuation, out var isContinued2, out packetCount2, out pageOverhead))
				{
					return false;
				}
				if (flag && !isContinued2)
				{
					return false;
				}
			}
			pageIndex = num;
			packetIndex = i;
			return true;
		}

		private Packet GetNextPacket(ref int pageIndex, ref int packetIndex)
		{
			if (_reader == null)
			{
				throw new ObjectDisposedException("PacketProvider");
			}
			if (_lastPacketPacketIndex != packetIndex || _lastPacketPageIndex != pageIndex || _lastPacket == null)
			{
				_lastPacket = null;
				if (_reader.GetPage(pageIndex, out var granulePos, out var isResync, out var _, out var isContinued, out var packetCount, out var pageOverhead))
				{
					_lastPacketPageIndex = pageIndex;
					_lastPacketPacketIndex = packetIndex;
					_lastPacket = CreatePacket(ref pageIndex, ref packetIndex, advance: true, granulePos, isResync, isContinued, packetCount, pageOverhead);
					_nextPacketPageIndex = pageIndex;
					_nextPacketPacketIndex = packetIndex;
				}
			}
			else
			{
				pageIndex = _nextPacketPageIndex;
				packetIndex = _nextPacketPacketIndex;
			}
			return _lastPacket;
		}

		private Packet CreatePacket(ref int pageIndex, ref int packetIndex, bool advance, long granulePos, bool isResync, bool isContinued, int packetCount, int pageOverhead)
		{
			Memory<byte> initialData = _reader.GetPagePackets(pageIndex)[packetIndex];
			List<int> list = new List<int>(2) { (pageIndex << 8) | packetIndex };
			int num = pageIndex;
			bool flag;
			bool flag2;
			if (isContinued && packetIndex == packetCount - 1)
			{
				flag = true;
				if (packetIndex > 0)
				{
					pageOverhead = 0;
				}
				int num2 = pageIndex;
				while (isContinued)
				{
					if (!_reader.GetPage(++num2, out granulePos, out isResync, out var isContinuation, out isContinued, out packetCount, out var pageOverhead2))
					{
						return null;
					}
					pageOverhead += pageOverhead2;
					if (!isContinuation | isResync)
					{
						break;
					}
					if (isContinued && packetCount > 1)
					{
						isContinued = false;
					}
					list.Add(num2 << 8);
				}
				flag2 = packetCount == 1;
				num = num2;
			}
			else
			{
				flag = packetIndex == 0;
				flag2 = packetIndex == packetCount - 1;
			}
			Packet packet = new Packet(list, this, initialData)
			{
				IsResync = isResync
			};
			if (flag)
			{
				packet.ContainerOverheadBits = pageOverhead * 8;
			}
			if (flag2)
			{
				packet.GranulePosition = granulePos;
				if (_reader.HasAllPages && num == _reader.PageCount - 1)
				{
					packet.IsEndOfStream = true;
				}
			}
			if (advance)
			{
				if (num != pageIndex)
				{
					pageIndex = num;
					packetIndex = 0;
				}
				if (packetIndex == packetCount - 1)
				{
					pageIndex++;
					packetIndex = 0;
				}
				else
				{
					packetIndex++;
				}
			}
			return packet;
		}

		Memory<byte> IPacketReader.GetPacketData(int pagePacketIndex)
		{
			int pageIndex = (pagePacketIndex >> 8) & 0xFFFFFF;
			int num = pagePacketIndex & 0xFF;
			Memory<byte>[] pagePackets = _reader.GetPagePackets(pageIndex);
			if (num < pagePackets.Length)
			{
				return pagePackets[num];
			}
			return Memory<byte>.Empty;
		}

		void IPacketReader.InvalidatePacketCache(IPacket packet)
		{
			if (_lastPacket == packet)
			{
				_lastPacket = null;
			}
		}
	}
	internal class PageReader : PageReaderBase, IPageData, IPageReader, IDisposable
	{
		private readonly Dictionary<int, IStreamPageReader> _streamReaders = new Dictionary<int, IStreamPageReader>();

		private readonly Func<NVorbis.Contracts.IPacketProvider, bool> _newStreamCallback;

		private readonly object _readLock = new object();

		private long _nextPageOffset;

		private ushort _pageSize;

		private Memory<byte>[] _packets;

		internal static Func<IPageData, int, IStreamPageReader> CreateStreamPageReader { get; set; } = (IPageData pr, int ss) => new StreamPageReader(pr, ss);

		public long PageOffset { get; private set; }

		public int StreamSerial { get; private set; }

		public int SequenceNumber { get; private set; }

		public PageFlags PageFlags { get; private set; }

		public long GranulePosition { get; private set; }

		public short PacketCount { get; private set; }

		public bool? IsResync { get; private set; }

		public bool IsContinued { get; private set; }

		public int PageOverhead { get; private set; }

		public PageReader(Stream stream, bool closeOnDispose, Func<NVorbis.Contracts.IPacketProvider, bool> newStreamCallback)
			: base(stream, closeOnDispose)
		{
			_newStreamCallback = newStreamCallback;
		}

		private ushort ParsePageHeader(byte[] pageBuf, int? streamSerial, bool? isResync)
		{
			byte b = pageBuf[26];
			int num = 0;
			int num2 = 0;
			bool isContinued = false;
			int num3 = 0;
			int num4 = 0;
			int num5 = 27;
			while (num4 < b)
			{
				byte b2 = pageBuf[num5];
				num3 += b2;
				num += b2;
				if (b2 < byte.MaxValue)
				{
					if (num3 > 0)
					{
						num2++;
					}
					num3 = 0;
				}
				num4++;
				num5++;
			}
			if (num3 > 0)
			{
				isContinued = pageBuf[b + 26] == byte.MaxValue;
				num2++;
			}
			StreamSerial = streamSerial ?? BitConverter.ToInt32(pageBuf, 14);
			SequenceNumber = BitConverter.ToInt32(pageBuf, 18);
			PageFlags = (PageFlags)pageBuf[5];
			GranulePosition = BitConverter.ToInt64(pageBuf, 6);
			PacketCount = (short)num2;
			IsResync = isResync;
			IsContinued = isContinued;
			PageOverhead = 27 + b;
			return (ushort)(PageOverhead + num);
		}

		private static Memory<byte>[] ReadPackets(int packetCount, Span<byte> segments, Memory<byte> dataBuffer)
		{
			Memory<byte>[] array = new Memory<byte>[packetCount];
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < segments.Length; i++)
			{
				byte b = segments[i];
				num3 += b;
				if (b < byte.MaxValue)
				{
					if (num3 > 0)
					{
						array[num++] = dataBuffer.Slice(num2, num3);
						num2 += num3;
					}
					num3 = 0;
				}
			}
			if (num3 > 0)
			{
				array[num] = dataBuffer.Slice(num2, num3);
			}
			return array;
		}

		public override void Lock()
		{
			Monitor.Enter(_readLock);
		}

		protected override bool CheckLock()
		{
			return Monitor.IsEntered(_readLock);
		}

		public override bool Release()
		{
			if (Monitor.IsEntered(_readLock))
			{
				Monitor.Exit(_readLock);
				return true;
			}
			return false;
		}

		protected override void SaveNextPageSearch()
		{
			_nextPageOffset = StreamPosition;
		}

		protected override void PrepareStreamForNextPage()
		{
			SeekStream(_nextPageOffset);
		}

		protected override bool AddPage(int streamSerial, byte[] pageBuf, bool isResync)
		{
			PageOffset = StreamPosition - pageBuf.Length;
			ParsePageHeader(pageBuf, streamSerial, isResync);
			if (PacketCount == 0)
			{
				return false;
			}
			_packets = ReadPackets(PacketCount, new Span<byte>(pageBuf, 27, pageBuf[26]), new Memory<byte>(pageBuf, 27 + pageBuf[26], pageBuf.Length - 27 - pageBuf[26]));
			if (_streamReaders.TryGetValue(streamSerial, out var value))
			{
				value.AddPage();
				if ((PageFlags & PageFlags.EndOfStream) == PageFlags.EndOfStream)
				{
					_streamReaders.Remove(StreamSerial);
				}
			}
			else
			{
				IStreamPageReader streamPageReader = CreateStreamPageReader(this, StreamSerial);
				streamPageReader.AddPage();
				_streamReaders.Add(StreamSerial, streamPageReader);
				if (!_newStreamCallback(streamPageReader.PacketProvider))
				{
					_streamReaders.Remove(StreamSerial);
					return false;
				}
			}
			return true;
		}

		public override bool ReadPageAt(long offset)
		{
			if (!CheckLock())
			{
				throw new InvalidOperationException("Must be locked prior to reading!");
			}
			if (offset == PageOffset)
			{
				return true;
			}
			byte[] array = new byte[282];
			SeekStream(offset);
			int cnt = EnsureRead(array, 0, 27);
			PageOffset = offset;
			if (VerifyHeader(array, 0, ref cnt))
			{
				_packets = null;
				_pageSize = ParsePageHeader(array, null, null);
				return true;
			}
			return false;
		}

		protected override void SetEndOfStreams()
		{
			foreach (KeyValuePair<int, IStreamPageReader> streamReader in _streamReaders)
			{
				streamReader.Value.SetEndOfStream();
			}
			_streamReaders.Clear();
		}

		public Memory<byte>[] GetPackets()
		{
			if (!CheckLock())
			{
				throw new InvalidOperationException("Must be locked!");
			}
			if (_packets == null)
			{
				byte[] array = new byte[_pageSize];
				SeekStream(PageOffset);
				EnsureRead(array, 0, _pageSize);
				_packets = ReadPackets(PacketCount, new Span<byte>(array, 27, array[26]), new Memory<byte>(array, 27 + array[26], array.Length - 27 - array[26]));
			}
			return _packets;
		}
	}
	internal abstract class PageReaderBase : IPageReader, IDisposable
	{
		private readonly ICrc _crc = CreateCrc();

		private readonly HashSet<int> _ignoredSerials = new HashSet<int>();

		private readonly byte[] _headerBuf = new byte[305];

		private byte[] _overflowBuf;

		private int _overflowBufIndex;

		private Stream _stream;

		private bool _closeOnDispose;

		internal static Func<ICrc> CreateCrc { get; set; } = () => new Crc();

		protected long StreamPosition => (_stream ?? throw new ObjectDisposedException("PageReaderBase")).Position;

		public long ContainerBits { get; private set; }

		public long WasteBits { get; private set; }

		protected PageReaderBase(Stream stream, bool closeOnDispose)
		{
			_stream = stream;
			_closeOnDispose = closeOnDispose;
		}

		private bool VerifyPage(byte[] headerBuf, int index, int cnt, out byte[] pageBuf, out int bytesRead)
		{
			byte b = headerBuf[index + 26];
			if (cnt - index < index + 27 + b)
			{
				pageBuf = null;
				bytesRead = 0;
				return false;
			}
			int num = 0;
			int i;
			for (i = 0; i < b; i++)
			{
				num += headerBuf[index + i + 27];
			}
			pageBuf = new byte[num + b + 27];
			Buffer.BlockCopy(headerBuf, index, pageBuf, 0, b + 27);
			bytesRead = EnsureRead(pageBuf, b + 27, num);
			if (bytesRead != num)
			{
				return false;
			}
			num = pageBuf.Length;
			_crc.Reset();
			for (i = 0; i < 22; i++)
			{
				_crc.Update(pageBuf[i]);
			}
			_crc.Update(0);
			_crc.Update(0);
			_crc.Update(0);
			_crc.Update(0);
			for (i += 4; i < num; i++)
			{
				_crc.Update(pageBuf[i]);
			}
			return _crc.Test(BitConverter.ToUInt32(pageBuf, 22));
		}

		private bool AddPage(byte[] pageBuf, bool isResync)
		{
			int num = BitConverter.ToInt32(pageBuf, 14);
			if (!_ignoredSerials.Contains(num))
			{
				if (AddPage(num, pageBuf, isResync))
				{
					ContainerBits += 8 * (27 + pageBuf[26]);
					return true;
				}
				_ignoredSerials.Add(num);
			}
			return false;
		}

		private void EnqueueData(byte[] buf, int count)
		{
			if (_overflowBuf != null)
			{
				byte[] array = new byte[_overflowBuf.Length - _overflowBufIndex + count];
				Buffer.BlockCopy(_overflowBuf, _overflowBufIndex, array, 0, array.Length - count);
				int srcOffset = buf.Length - count;
				Buffer.BlockCopy(buf, srcOffset, array, array.Length - count, count);
				_overflowBufIndex = 0;
			}
			else
			{
				_overflowBuf = buf;
				_overflowBufIndex = buf.Length - count;
			}
		}

		private void ClearEnqueuedData(int count)
		{
			if (_overflowBuf != null && (_overflowBufIndex += count) >= _overflowBuf.Length)
			{
				_overflowBuf = null;
			}
		}

		private int FillHeader(byte[] buf, int index, int count, int maxTries = 10)
		{
			int num = 0;
			if (_overflowBuf != null)
			{
				num = Math.Min(_overflowBuf.Length - _overflowBufIndex, count);
				Buffer.BlockCopy(_overflowBuf, _overflowBufIndex, buf, index, num);
				index += num;
				count -= num;
				if ((_overflowBufIndex += num) == _overflowBuf.Length)
				{
					_overflowBuf = null;
				}
			}
			if (count > 0)
			{
				num += EnsureRead(buf, index, count, maxTries);
			}
			return num;
		}

		private bool VerifyHeader(byte[] buffer, int index, ref int cnt, bool isFromReadNextPage)
		{
			if (buffer[index] == 79 && buffer[index + 1] == 103 && buffer[index + 2] == 103 && buffer[index + 3] == 83)
			{
				if (cnt < 27)
				{
					if (isFromReadNextPage)
					{
						cnt += FillHeader(buffer, 27 - cnt + index, 27 - cnt);
					}
					else
					{
						cnt += EnsureRead(buffer, 27 - cnt + index, 27 - cnt);
					}
				}
				if (cnt >= 27)
				{
					byte b = buffer[index + 26];
					if (isFromReadNextPage)
					{
						cnt += FillHeader(buffer, index + 27, b);
					}
					else
					{
						cnt += EnsureRead(buffer, index + 27, b);
					}
					if (cnt == index + 27 + b)
					{
						return true;
					}
				}
			}
			return false;
		}

		protected int EnsureRead(byte[] buf, int index, int count, int maxTries = 10)
		{
			int num = 0;
			int num2 = 0;
			do
			{
				int num3 = _stream.Read(buf, index + num, count - num);
				if (num3 == 0 && ++num2 == maxTries)
				{
					break;
				}
				num += num3;
			}
			while (num < count);
			return num;
		}

		/// <summary>
		/// Verifies the sync sequence and loads the rest of the header.
		/// </summary>
		/// <returns><see langword="true" /> if successful, otherwise <see langword="false" />.</returns>
		protected bool VerifyHeader(byte[] buffer, int index, ref int cnt)
		{
			return VerifyHeader(buffer, index, ref cnt, isFromReadNextPage: false);
		}

		/// <summary>
		/// Seeks the underlying stream to the requested position.
		/// </summary>
		/// <param name="offset">A byte offset relative to the origin parameter.</param>
		/// <returns>The new position of the stream.</returns>
		/// <exception cref="T:System.InvalidOperationException">The stream is not seekable.</exception>
		protected long SeekStream(long offset)
		{
			if (!CheckLock())
			{
				throw new InvalidOperationException("Must be locked prior to reading!");
			}
			return _stream.Seek(offset, SeekOrigin.Begin);
		}

		protected virtual void PrepareStreamForNextPage()
		{
		}

		protected virtual void SaveNextPageSearch()
		{
		}

		protected abstract bool AddPage(int streamSerial, byte[] pageBuf, bool isResync);

		protected abstract void SetEndOfStreams();

		public virtual void Lock()
		{
		}

		protected virtual bool CheckLock()
		{
			return true;
		}

		public virtual bool Release()
		{
			return false;
		}

		public bool ReadNextPage()
		{
			if (!CheckLock())
			{
				throw new InvalidOperationException("Must be locked prior to reading!");
			}
			bool isResync = false;
			int num = 0;
			PrepareStreamForNextPage();
			int num2;
			while ((num2 = FillHeader(_headerBuf, num, 27 - num)) > 0)
			{
				num2 += num;
				for (int i = 0; i < num2 - 4; i++)
				{
					if (VerifyHeader(_headerBuf, i, ref num2, isFromReadNextPage: true))
					{
						if (VerifyPage(_headerBuf, i, num2, out var pageBuf, out var bytesRead))
						{
							ClearEnqueuedData(bytesRead);
							SaveNextPageSearch();
							if (AddPage(pageBuf, isResync))
							{
								return true;
							}
							WasteBits += pageBuf.Length * 8;
							num = 0;
							num2 = 0;
							break;
						}
						if (pageBuf != null)
						{
							EnqueueData(pageBuf, bytesRead);
						}
					}
					WasteBits += 8L;
					isResync = true;
				}
				if (num2 >= 3)
				{
					_headerBuf[0] = _headerBuf[num2 - 3];
					_headerBuf[1] = _headerBuf[num2 - 2];
					_headerBuf[2] = _headerBuf[num2 - 1];
					num = 3;
				}
			}
			if (num2 == 0)
			{
				SetEndOfStreams();
			}
			return false;
		}

		public abstract bool ReadPageAt(long offset);

		public void Dispose()
		{
			SetEndOfStreams();
			if (_closeOnDispose)
			{
				_stream?.Dispose();
			}
			_stream = null;
		}
	}
	internal class StreamPageReader : IStreamPageReader
	{
		private readonly IPageData _reader;

		private readonly List<long> _pageOffsets = new List<long>();

		private int _lastSeqNbr;

		private int? _firstDataPageIndex;

		private long _maxGranulePos;

		private int _lastPageIndex = -1;

		private long _lastPageGranulePos;

		private bool _lastPageIsResync;

		private bool _lastPageIsContinuation;

		private bool _lastPageIsContinued;

		private int _lastPagePacketCount;

		private int _lastPageOverhead;

		private Memory<byte>[] _cachedPagePackets;

		internal static Func<IStreamPageReader, int, NVorbis.Contracts.IPacketProvider> CreatePacketProvider { get; set; } = (IStreamPageReader pr, int ss) => new PacketProvider(pr, ss);

		public NVorbis.Contracts.IPacketProvider PacketProvider { get; private set; }

		public int PageCount => _pageOffsets.Count;

		public bool HasAllPages { get; private set; }

		public long? MaxGranulePosition
		{
			get
			{
				if (!HasAllPages)
				{
					return null;
				}
				return _maxGranulePos;
			}
		}

		public int FirstDataPageIndex => FindFirstDataPage();

		public StreamPageReader(IPageData pageReader, int streamSerial)
		{
			_reader = pageReader;
			PacketProvider = CreatePacketProvider(this, streamSerial);
		}

		public void AddPage()
		{
			if (HasAllPages)
			{
				return;
			}
			if (_reader.GranulePosition != -1)
			{
				if (!_firstDataPageIndex.HasValue && _reader.GranulePosition > 0)
				{
					_firstDataPageIndex = _pageOffsets.Count;
				}
				else if (_maxGranulePos > _reader.GranulePosition)
				{
					throw new InvalidDataException("Granule Position regressed?!");
				}
				_maxGranulePos = _reader.GranulePosition;
			}
			else if (_firstDataPageIndex.HasValue && (!_reader.IsContinued || _reader.PacketCount != 1))
			{
				throw new InvalidDataException("Granule Position was -1 but page does not have exactly 1 continued packet.");
			}
			if ((_reader.PageFlags & PageFlags.EndOfStream) != 0)
			{
				HasAllPages = true;
			}
			if (_reader.IsResync.Value || (_lastSeqNbr != 0 && _lastSeqNbr + 1 != _reader.SequenceNumber))
			{
				_pageOffsets.Add(-_reader.PageOffset);
			}
			else
			{
				_pageOffsets.Add(_reader.PageOffset);
			}
			_lastSeqNbr = _reader.SequenceNumber;
		}

		public Memory<byte>[] GetPagePackets(int pageIndex)
		{
			if (_cachedPagePackets != null && _lastPageIndex == pageIndex)
			{
				return _cachedPagePackets;
			}
			long num = _pageOffsets[pageIndex];
			if (num < 0)
			{
				num = -num;
			}
			_reader.Lock();
			try
			{
				_reader.ReadPageAt(num);
				Memory<byte>[] packets = _reader.GetPackets();
				if (pageIndex == _lastPageIndex)
				{
					_cachedPagePackets = packets;
				}
				return packets;
			}
			finally
			{
				_reader.Release();
			}
		}

		public int FindPage(long granulePos)
		{
			int num = -1;
			if (granulePos == 0L)
			{
				num = FindFirstDataPage();
			}
			else
			{
				int num2 = _pageOffsets.Count - 1;
				if (GetPageRaw(num2, out var pageGranulePos))
				{
					if (granulePos < pageGranulePos)
					{
						num = FindPageBisection(granulePos, FindFirstDataPage(), num2, pageGranulePos);
					}
					else
					{
						num = ((granulePos <= pageGranulePos) ? (num2 + 1) : FindPageForward(num2, pageGranulePos, granulePos));
					}
				}
			}
			if (num == -1)
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			return num;
		}

		private int FindFirstDataPage()
		{
			while (!_firstDataPageIndex.HasValue)
			{
				if (!GetPageRaw(_pageOffsets.Count, out var _))
				{
					return -1;
				}
			}
			return _firstDataPageIndex.Value;
		}

		private int FindPageForward(int pageIndex, long pageGranulePos, long granulePos)
		{
			while (pageGranulePos <= granulePos)
			{
				if (++pageIndex == _pageOffsets.Count)
				{
					if (!GetNextPageGranulePos(out pageGranulePos))
					{
						if (MaxGranulePosition < granulePos)
						{
							pageIndex = -1;
						}
						break;
					}
				}
				else if (!GetPageRaw(pageIndex, out pageGranulePos))
				{
					pageIndex = -1;
					break;
				}
			}
			return pageIndex;
		}

		private bool GetNextPageGranulePos(out long granulePos)
		{
			int count = _pageOffsets.Count;
			while (count == _pageOffsets.Count && !HasAllPages)
			{
				_reader.Lock();
				try
				{
					if (!_reader.ReadNextPage())
					{
						HasAllPages = true;
					}
					else if (count < _pageOffsets.Count)
					{
						granulePos = _reader.GranulePosition;
						return true;
					}
				}
				finally
				{
					_reader.Release();
				}
			}
			granulePos = 0L;
			return false;
		}

		private int FindPageBisection(long granulePos, int low, int high, long highGranulePos)
		{
			long num = 0L;
			int num2;
			while ((num2 = high - low) > 0)
			{
				int num3 = low + (int)((double)num2 * ((double)(granulePos - num) / (double)(highGranulePos - num)));
				if (!GetPageRaw(num3, out var pageGranulePos))
				{
					return -1;
				}
				if (pageGranulePos > granulePos)
				{
					high = num3;
					highGranulePos = pageGranulePos;
					continue;
				}
				if (pageGranulePos < granulePos)
				{
					low = num3 + 1;
					num = pageGranulePos + 1;
					continue;
				}
				return num3 + 1;
			}
			return low;
		}

		private bool GetPageRaw(int pageIndex, out long pageGranulePos)
		{
			long num = _pageOffsets[pageIndex];
			if (num < 0)
			{
				num = -num;
			}
			_reader.Lock();
			try
			{
				if (_reader.ReadPageAt(num))
				{
					pageGranulePos = _reader.GranulePosition;
					return true;
				}
				pageGranulePos = 0L;
				return false;
			}
			finally
			{
				_reader.Release();
			}
		}

		public bool GetPage(int pageIndex, out long granulePos, out bool isResync, out bool isContinuation, out bool isContinued, out int packetCount, out int pageOverhead)
		{
			if (_lastPageIndex == pageIndex)
			{
				granulePos = _lastPageGranulePos;
				isResync = _lastPageIsResync;
				isContinuation = _lastPageIsContinuation;
				isContinued = _lastPageIsContinued;
				packetCount = _lastPagePacketCount;
				pageOverhead = _lastPageOverhead;
				return true;
			}
			_reader.Lock();
			try
			{
				while (pageIndex >= _pageOffsets.Count && !HasAllPages && _reader.ReadNextPage())
				{
					if (pageIndex < _pageOffsets.Count)
					{
						isResync = _reader.IsResync.Value;
						ReadPageData(pageIndex, out granulePos, out isContinuation, out isContinued, out packetCount, out pageOverhead);
						return true;
					}
				}
			}
			finally
			{
				_reader.Release();
			}
			if (pageIndex < _pageOffsets.Count)
			{
				long num = _pageOffsets[pageIndex];
				if (num < 0)
				{
					isResync = true;
					num = -num;
				}
				else
				{
					isResync = false;
				}
				_reader.Lock();
				try
				{
					if (_reader.ReadPageAt(num))
					{
						_lastPageIsResync = isResync;
						ReadPageData(pageIndex, out granulePos, out isContinuation, out isContinued, out packetCount, out pageOverhead);
						return true;
					}
				}
				finally
				{
					_reader.Release();
				}
			}
			granulePos = 0L;
			isResync = false;
			isContinuation = false;
			isContinued = false;
			packetCount = 0;
			pageOverhead = 0;
			return false;
		}

		private void ReadPageData(int pageIndex, out long granulePos, out bool isContinuation, out bool isContinued, out int packetCount, out int pageOverhead)
		{
			_cachedPagePackets = null;
			_lastPageGranulePos = (granulePos = _reader.GranulePosition);
			_lastPageIsContinuation = (isContinuation = (_reader.PageFlags & PageFlags.ContinuesPacket) != 0);
			_lastPageIsContinued = (isContinued = _reader.IsContinued);
			_lastPagePacketCount = (packetCount = _reader.PacketCount);
			_lastPageOverhead = (pageOverhead = _reader.PageOverhead);
			_lastPageIndex = pageIndex;
		}

		public void SetEndOfStream()
		{
			HasAllPages = true;
		}
	}
}
namespace NVorbis.Contracts
{
	internal class HuffmanListNode
	{
		internal int Value;

		internal int Length;

		internal int Bits;

		internal int Mask;
	}
	internal interface ICodebook
	{
		int Dimensions { get; }

		int Entries { get; }

		int MapType { get; }

		float this[int entry, int dim] { get; }

		void Init(IPacket packet, IHuffman huffman);

		int DecodeScalar(IPacket packet);
	}
	/// <summary>
	/// Encapsulates a method that initializes a stream reader, optionally ignoring the stream if desired.
	/// </summary>
	/// <param name="packetProvider">The <see cref="T:NVorbis.Contracts.IPacketProvider" /> instance for the new stream.</param>
	/// <returns><see langword="true" /> to process the stream, otherwise <see langword="false" />.</returns>
	public delegate bool NewStreamHandler(IPacketProvider packetProvider);
	/// <summary>
	/// Provides an interface for a Vorbis logical stream container.
	/// </summary>
	public interface IContainerReader : IDisposable
	{
		/// <summary>
		/// Gets or sets the callback to invoke when a new stream is encountered in the container.
		/// </summary>
		NewStreamHandler NewStreamCallback { get; set; }

		/// <summary>
		/// Gets whether the underlying stream can seek.
		/// </summary>
		bool CanSeek { get; }

		/// <summary>
		/// Gets the number of bits dedicated to container framing and overhead.
		/// </summary>
		long ContainerBits { get; }

		/// <summary>
		/// Gets the number of bits that were skipped due to container framing and overhead.
		/// </summary>
		long WasteBits { get; }

		/// <summary>
		/// Returns a read-only list of the logical streams discovered in this container.
		/// </summary>
		IReadOnlyList<IPacketProvider> GetStreams();

		/// <summary>
		/// Attempts to initialize the container.
		/// </summary>
		/// <returns><see langword="true" /> if successful, otherwise <see langword="false" />.</returns>
		bool TryInit();

		/// <summary>
		/// Searches for the next logical stream in the container.
		/// </summary>
		/// <returns><see langword="true" /> if a new stream was found, otherwise <see langword="false" />.</returns>
		bool FindNextStream();
	}
	internal interface IFactory
	{
		ICodebook CreateCodebook();

		IFloor CreateFloor(IPacket packet);

		IResidue CreateResidue(IPacket packet);

		IMapping CreateMapping(IPacket packet);

		IMode CreateMode();

		IMdct CreateMdct();

		IHuffman CreateHuffman();
	}
	internal interface IFloor
	{
		void Init(IPacket packet, int channels, int block0Size, int block1Size, ICodebook[] codebooks);

		IFloorData Unpack(IPacket packet, int blockSize, int channel);

		void Apply(IFloorData floorData, int blockSize, float[] residue);
	}
	internal interface IFloorData
	{
		bool ExecuteChannel { get; }

		bool ForceEnergy { get; set; }

		bool ForceNoEnergy { get; set; }
	}
	internal interface IHuffman
	{
		int TableBits { get; }

		IReadOnlyList<HuffmanListNode> PrefixTree { get; }

		IReadOnlyList<HuffmanListNode> OverflowList { get; }

		void GenerateTable(IReadOnlyList<int> value, int[] lengthList, int[] codeList);
	}
	internal interface IMapping
	{
		void Init(IPacket packet, int channels, IFloor[] floors, IResidue[] residues, IMdct mdct);

		void DecodePacket(IPacket packet, int blockSize, int channels, float[][] buffer);
	}
	internal interface IMdct
	{
		void Reverse(float[] samples, int sampleCount);
	}
	internal interface IMode
	{
		void Init(IPacket packet, int channels, int block0Size, int block1Size, IMapping[] mappings);

		bool Decode(IPacket packet, float[][] buffer, out int packetStartindex, out int packetValidLength, out int packetTotalLength);

		int GetPacketSampleCount(IPacket packet);
	}
	/// <summary>
	/// Describes a packet of data from a data stream.
	/// </summary>
	public interface IPacket
	{
		/// <summary>
		/// Gets whether this packet occurs immediately following a loss of sync in the stream.
		/// </summary>
		bool IsResync { get; }

		/// <summary>
		/// Gets whether this packet did not read its full data.
		/// </summary>
		bool IsShort { get; }

		/// <summary>
		/// Gets the granule position of the packet, if known.
		/// </summary>
		long? GranulePosition { get; }

		/// <summary>
		/// Gets whether the packet is the last packet of the stream.
		/// </summary>
		bool IsEndOfStream { get; }

		/// <summary>
		/// Gets the number of bits read from the packet.
		/// </summary>
		int BitsRead { get; }

		/// <summary>
		/// Gets the number of bits left in the packet.
		/// </summary>
		int BitsRemaining { get; }

		/// <summary>
		/// Gets the number of container overhead bits associated with this packet.
		/// </summary>
		int ContainerOverheadBits { get; }

		/// <summary>
		/// Attempts to read the specified number of bits from the packet.  Does not advance the read position.
		/// </summary>
		/// <param name="count">The number of bits to read.</param>
		/// <param name="bitsRead">Outputs the actual number of bits read.</param>
		/// <returns>The value of the bits read.</returns>
		ulong TryPeekBits(int count, out int bitsRead);

		/// <summary>
		/// Advances the read position by the the specified number of bits.
		/// </summary>
		/// <param name="count">The number of bits to skip reading.</param>
		void SkipBits(int count);

		/// <summary>
		/// Reads the specified number of bits from the packet and advances the read position.
		/// </summary>
		/// <param name="count">The number of bits to read.</param>
		/// <returns>The value read.  If not enough bits remained, this will be a truncated value.</returns>
		ulong ReadBits(int count);

		/// <summary>
		/// Frees the buffers and caching for the packet instance.
		/// </summary>
		void Done();

		/// <summary>
		/// Resets the read buffers to the beginning of the packet.
		/// </summary>
		void Reset();
	}
	/// <summary>
	/// Encapsulates a method that calculates the number of granules decodable from the specified packet.
	/// </summary>
	/// <param name="packet">The <see cref="T:NVorbis.Contracts.IPacket" /> to calculate.</param>
	/// <returns>The calculated number of granules.</returns>
	public delegate int GetPacketGranuleCount(IPacket packet);
	/// <summary>
	/// Describes an interface for a packet stream reader.
	/// </summary>
	public interface IPacketProvider
	{
		/// <summary>
		/// Gets whether the provider supports seeking.
		/// </summary>
		bool CanSeek { get; }

		/// <summary>
		/// Gets the serial number of this provider's data stream.
		/// </summary>
		int StreamSerial { get; }

		/// <summary>
		/// Gets the next packet in the stream and advances to the next packet position.
		/// </summary>
		/// <returns>The <see cref="T:NVorbis.Contracts.IPacket" /> instance for the next packet if available, otherwise <see langword="null" />.</returns>
		IPacket GetNextPacket();

		/// <summary>
		/// Gets the next packet in the stream without advancing to the next packet position.
		/// </summary>
		/// <returns>The <see cref="T:NVorbis.Contracts.IPacket" /> instance for the next packet if available, otherwise <see langword="null" />.</returns>
		IPacket PeekNextPacket();

		/// <summary>
		/// Seeks the stream to the packet that is prior to the requested granule position by the specified preroll number of packets.
		/// </summary>
		/// <param name="granulePos">The granule position to seek to.</param>
		/// <param name="preRoll">The number of packets to seek backward prior to the granule position.</param>
		/// <param name="getPacketGranuleCount">A <see cref="T:NVorbis.Contracts.GetPacketGranuleCount" /> delegate that returns the number of granules in the specified packet.</param>
		/// <returns>The granule position at the start of the packet containing the requested position.</returns>
		long SeekTo(long granulePos, int preRoll, GetPacketGranuleCount getPacketGranuleCount);

		/// <summary>
		/// Gets the total number of granule available in the stream.
		/// </summary>
		long GetGranuleCount();
	}
	internal interface IResidue
	{
		void Init(IPacket packet, int channels, ICodebook[] codebooks);

		void Decode(IPacket packet, bool[] doNotDecodeChannel, int blockSize, float[][] buffer);
	}
	/// <summary>
	/// Describes a stream decoder instance for Vorbis data.
	/// </summary>
	public interface IStreamDecoder : IDisposable
	{
		/// <summary>
		/// Gets the number of channels in the stream.
		/// </summary>
		int Channels { get; }

		/// <summary>
		/// Gets the sample rate of the stream.
		/// </summary>
		int SampleRate { get; }

		/// <summary>
		/// Gets the upper bitrate limit for the stream, if specified.
		/// </summary>
		int UpperBitrate { get; }

		/// <summary>
		/// Gets the nominal bitrate of the stream, if specified.  May be calculated from <see cref="P:NVorbis.Contracts.IStreamDecoder.LowerBitrate" /> and <see cref="P:NVorbis.Contracts.IStreamDecoder.UpperBitrate" />.
		/// </summary>
		int NominalBitrate { get; }

		/// <summary>
		/// Gets the lower bitrate limit for the stream, if specified.
		/// </summary>
		int LowerBitrate { get; }

		/// <summary>
		/// Gets the tag data from the stream's header.
		/// </summary>
		ITagData Tags { get; }

		/// <summary>
		/// Gets the total duration of the decoded stream.
		/// </summary>
		TimeSpan TotalTime { get; }

		/// <summary>
		/// Gets the total number of samples in the decoded stream.
		/// </summary>
		long TotalSamples { get; }

		/// <summary>
		/// Gets or sets the current time position of the stream.
		/// </summary>
		TimeSpan TimePosition { get; set; }

		/// <summary>
		/// Gets or sets the current sample position of the stream.
		/// </summary>
		long SamplePosition { get; set; }

		/// <summary>
		/// Gets or sets whether to clip samples returned by <see cref="M:NVorbis.Contracts.IStreamDecoder.Read(System.Span{System.Single},System.Int32,System.Int32)" />.
		/// </summary>
		bool ClipSamples { get; set; }

		/// <summary>
		/// Gets whether <see cref="M:NVorbis.Contracts.IStreamDecoder.Read(System.Span{System.Single},System.Int32,System.Int32)" /> has returned any clipped samples.
		/// </summary>
		bool HasClipped { get; }

		/// <summary>
		/// Gets whether the decoder has reached the end of the stream.
		/// </summary>
		bool IsEndOfStream { get; }

		/// <summary>
		/// Gets the <see cref="T:NVorbis.Contracts.IStreamStats" /> instance for this stream.
		/// </summary>
		IStreamStats Stats { get; }

		/// <summary>
		/// Seeks the stream by the specified duration.
		/// </summary>
		/// <param name="timePosition">The relative time to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		void SeekTo(TimeSpan timePosition, SeekOrigin seekOrigin = SeekOrigin.Begin);

		/// <summary>
		/// Seeks the stream by the specified sample count.
		/// </summary>
		/// <param name="samplePosition">The relative sample position to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		void SeekTo(long samplePosition, SeekOrigin seekOrigin = SeekOrigin.Begin);

		/// <summary>
		/// Reads samples into the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer to read the samples into.</param>
		/// <param name="offset">The index to start reading samples into the buffer.</param>
		/// <param name="count">The number of samples that should be read into the buffer.  Must be a multiple of <see cref="P:NVorbis.Contracts.IStreamDecoder.Channels" />.</param>
		/// <returns>The number of samples read into the buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the buffer is too small or <paramref name="offset" /> is less than zero.</exception>
		/// <remarks>The data populated into <paramref name="buffer" /> is interleaved by channel in normal PCM fashion: Left, Right, Left, Right, Left, Right</remarks>
		int Read(Span<float> buffer, int offset, int count);
	}
	/// <summary>
	/// Describes an interface for reading statistics about the current stream.
	/// </summary>
	public interface IStreamStats
	{
		/// <summary>
		/// Gets the calculated bit rate of audio stream data for the everything decoded so far.
		/// </summary>
		int EffectiveBitRate { get; }

		/// <summary>
		/// Gets the calculated bit rate per second of audio for the last two packets.
		/// </summary>
		int InstantBitRate { get; }

		/// <summary>
		/// Gets the number of framing bits used by the container.
		/// </summary>
		long ContainerBits { get; }

		/// <summary>
		/// Gets the number of bits read that do not contribute to the output audio.  Does not include framing bits from the container.
		/// </summary>
		long OverheadBits { get; }

		/// <summary>
		/// Gets the number of bits read that contribute to the output audio.
		/// </summary>
		long AudioBits { get; }

		/// <summary>
		/// Gets the number of bits skipped.
		/// </summary>
		long WasteBits { get; }

		/// <summary>
		/// Gets the number of packets read.
		/// </summary>
		int PacketCount { get; }

		/// <summary>
		/// Resets the counters for bit rate and bits.
		/// </summary>
		void ResetStats();
	}
	/// <summary>
	/// Describes an interface to tag data.
	/// </summary>
	public interface ITagData
	{
		/// <summary>
		/// Gets the full list of tags encountered in the stream.
		/// </summary>
		IReadOnlyDictionary<string, IReadOnlyList<string>> All { get; }

		/// <summary>
		/// The vendor string from the stream header.
		/// </summary>
		string EncoderVendor { get; }

		/// <summary>
		/// Track/Work name.
		/// </summary>
		string Title { get; }

		/// <summary>
		/// Track version name.
		/// </summary>
		string Version { get; }

		/// <summary>
		/// The collection name to which this track belongs.
		/// </summary>
		string Album { get; }

		/// <summary>
		/// The track number of this piece if part of a specific larger collection or album.
		/// </summary>
		string TrackNumber { get; }

		/// <summary>
		/// The artist generally considered responsible for the work.
		/// </summary>
		string Artist { get; }

		/// <summary>
		/// The artist(s) who performed the work.
		/// </summary>
		IReadOnlyList<string> Performers { get; }

		/// <summary>
		/// Copyright attribution.
		/// </summary>
		string Copyright { get; }

		/// <summary>
		/// License information.
		/// </summary>
		string License { get; }

		/// <summary>
		/// The organization producing the track.
		/// </summary>
		string Organization { get; }

		/// <summary>
		/// A short text description of the contents.
		/// </summary>
		string Description { get; }

		/// <summary>
		/// A short text indication of the music genre.
		/// </summary>
		IReadOnlyList<string> Genres { get; }

		/// <summary>
		/// Date the track was recorded.  May have other dates with descriptions.
		/// </summary>
		IReadOnlyList<string> Dates { get; }

		/// <summary>
		/// Location where the track was recorded.
		/// </summary>
		IReadOnlyList<string> Locations { get; }

		/// <summary>
		/// Contact information for the creators or distributors of the track.
		/// </summary>
		string Contact { get; }

		/// <summary>
		/// The International Standard Recording Code number for the track.
		/// </summary>
		string Isrc { get; }

		/// <summary>
		/// Retrieves the value of a tag as a single value.
		/// </summary>
		/// <param name="key">The tag name to retrieve.</param>
		/// <param name="concatenate"><see langword="true" /> to concatenate multiple instances into multiple lines. <see langword="false" /> to return just the last instance.</param>
		/// <returns>The requested tag value, if available.  Otherwise <see langword="null" />.</returns>
		string GetTagSingle(string key, bool concatenate = false);

		/// <summary>
		/// Retrieves the values of a tag.
		/// </summary>
		/// <param name="key">The tag name to retrieve.</param>
		/// <returns>An <see cref="T:System.Collections.Generic.IReadOnlyList`1" /> containing the values in the order read from the stream.</returns>
		IReadOnlyList<string> GetTagMulti(string key);
	}
	/// <summary>
	/// Describes the interface for <see cref="T:NVorbis.VorbisReader" />.
	/// </summary>
	public interface IVorbisReader : IDisposable
	{
		/// <summary>
		/// Gets the number of bits read that are related to framing and transport alone.
		/// </summary>
		long ContainerOverheadBits { get; }

		/// <summary>
		/// Gets the number of bits skipped in the container due to framing, ignored streams, or sync loss.
		/// </summary>
		long ContainerWasteBits { get; }

		/// <summary>
		/// Gets the list of <see cref="T:NVorbis.Contracts.IStreamDecoder" /> instances associated with the loaded file / container.
		/// </summary>
		IReadOnlyList<IStreamDecoder> Streams { get; }

		/// <summary>
		/// Gets the currently-selected stream's index.
		/// </summary>
		int StreamIndex { get; }

		/// <summary>
		/// Gets the number of channels in the stream.
		/// </summary>
		int Channels { get; }

		/// <summary>
		/// Gets the sample rate of the stream.
		/// </summary>
		int SampleRate { get; }

		/// <summary>
		/// Gets the upper bitrate limit for the stream, if specified.
		/// </summary>
		int UpperBitrate { get; }

		/// <summary>
		/// Gets the nominal bitrate of the stream, if specified.  May be calculated from <see cref="P:NVorbis.Contracts.IVorbisReader.LowerBitrate" /> and <see cref="P:NVorbis.Contracts.IVorbisReader.UpperBitrate" />.
		/// </summary>
		int NominalBitrate { get; }

		/// <summary>
		/// Gets the lower bitrate limit for the stream, if specified.
		/// </summary>
		int LowerBitrate { get; }

		/// <summary>
		/// Gets the total duration of the decoded stream.
		/// </summary>
		TimeSpan TotalTime { get; }

		/// <summary>
		/// Gets the total number of samples in the decoded stream.
		/// </summary>
		long TotalSamples { get; }

		/// <summary>
		/// Gets or sets whether to clip samples returned by <see cref="M:NVorbis.Contracts.IVorbisReader.ReadSamples(System.Single[],System.Int32,System.Int32)" />.
		/// </summary>
		bool ClipSamples { get; set; }

		/// <summary>
		/// Gets or sets the current time position of the stream.
		/// </summary>
		TimeSpan TimePosition { get; set; }

		/// <summary>
		/// Gets or sets the current sample position of the stream.
		/// </summary>
		long SamplePosition { get; set; }

		/// <summary>
		/// Gets whether <see cref="M:NVorbis.Contracts.IVorbisReader.ReadSamples(System.Single[],System.Int32,System.Int32)" /> has returned any clipped samples.
		/// </summary>
		bool HasClipped { get; }

		/// <summary>
		/// Gets whether the current stream has ended.
		/// </summary>
		bool IsEndOfStream { get; }

		/// <summary>
		/// Gets the <see cref="T:NVorbis.Contracts.IStreamStats" /> instance for this stream.
		/// </summary>
		IStreamStats StreamStats { get; }

		/// <summary>
		/// Gets the tag data from the stream's header.
		/// </summary>
		ITagData Tags { get; }

		/// <summary>
		/// Raised when a new stream has been encountered in the file or container.
		/// </summary>
		event EventHandler<NewStreamEventArgs> NewStream;

		/// <summary>
		/// Searches for the next stream in a concatenated file.  Will raise <see cref="E:NVorbis.Contracts.IVorbisReader.NewStream" /> for the found stream, and will add it to <see cref="P:NVorbis.Contracts.IVorbisReader.Streams" /> if not marked as ignored.
		/// </summary>
		/// <returns><see langword="true" /> if a new stream was found, otherwise <see langword="false" />.</returns>
		bool FindNextStream();

		/// <summary>
		/// Switches to an alternate logical stream.
		/// </summary>
		/// <param name="index">The logical stream index to switch to</param>
		/// <returns><see langword="true" /> if the properties of the logical stream differ from those of the one previously being decoded. Otherwise, <see langword="false" />.</returns>
		bool SwitchStreams(int index);

		/// <summary>
		/// Reads samples into the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer to read the samples into.</param>
		/// <param name="offset">The index to start reading samples into the buffer.</param>
		/// <param name="count">The number of samples that should be read into the buffer.  Must be a multiple of <see cref="P:NVorbis.Contracts.IVorbisReader.Channels" />.</param>
		/// <returns>The number of samples read into the buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the buffer is too small or <paramref name="offset" /> is less than zero.</exception>
		/// <remarks>The data populated into <paramref name="buffer" /> is interleaved by channel in normal PCM fashion: Left, Right, Left, Right, Left, Right</remarks>
		int ReadSamples(float[] buffer, int offset, int count);

		/// <summary>
		/// Seeks the stream by the specified duration.
		/// </summary>
		/// <param name="timePosition">The relative time to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		void SeekTo(TimeSpan timePosition, SeekOrigin seekOrigin = SeekOrigin.Begin);

		/// <summary>
		/// Seeks the stream by the specified sample count.
		/// </summary>
		/// <param name="samplePosition">The relative sample position to seek to.</param>
		/// <param name="seekOrigin">The reference point used to obtain the new position.</param>
		void SeekTo(long samplePosition, SeekOrigin seekOrigin = SeekOrigin.Begin);
	}
	/// <summary>
	/// Contains data for parameter change events.
	/// </summary>
	public class ParameterChangeEventArgs : EventArgs
	{
		/// <summary>
		/// Get the new number of channels in the stream.
		/// </summary>
		public int Channels { get; }

		/// <summary>
		/// Gets the new sample rate of the stream.
		/// </summary>
		public int SampleRate { get; }

		/// <summary>
		/// Creates a new instance of <see cref="T:NVorbis.Contracts.ParameterChangeEventArgs" />.
		/// </summary>
		/// <param name="channels">The new number of channels.</param>
		/// <param name="sampleRate">The new sample rate.</param>
		public ParameterChangeEventArgs(int channels, int sampleRate)
		{
			Channels = channels;
			SampleRate = sampleRate;
		}
	}
}
namespace NVorbis.Contracts.Ogg
{
	internal interface ICrc
	{
		void Reset();

		void Update(int nextVal);

		bool Test(uint checkCrc);
	}
	internal interface IForwardOnlyPacketProvider : IPacketProvider
	{
		bool AddPage(byte[] buf, bool isResync);

		void SetEndOfStream();
	}
	internal interface IPacketReader
	{
		Memory<byte> GetPacketData(int pagePacketIndex);

		void InvalidatePacketCache(IPacket packet);
	}
	internal interface IPageData : IPageReader, IDisposable
	{
		long PageOffset { get; }

		int StreamSerial { get; }

		int SequenceNumber { get; }

		PageFlags PageFlags { get; }

		long GranulePosition { get; }

		short PacketCount { get; }

		bool? IsResync { get; }

		bool IsContinued { get; }

		int PageOverhead { get; }

		Memory<byte>[] GetPackets();
	}
	internal interface IPageReader : IDisposable
	{
		long ContainerBits { get; }

		long WasteBits { get; }

		void Lock();

		bool Release();

		bool ReadNextPage();

		bool ReadPageAt(long offset);
	}
	internal interface IStreamPageReader
	{
		IPacketProvider PacketProvider { get; }

		int PageCount { get; }

		bool HasAllPages { get; }

		long? MaxGranulePosition { get; }

		int FirstDataPageIndex { get; }

		void AddPage();

		Memory<byte>[] GetPagePackets(int pageIndex);

		int FindPage(long granulePos);

		bool GetPage(int pageIndex, out long granulePos, out bool isResync, out bool isContinuation, out bool isContinued, out int packetCount, out int pageOverhead);

		void SetEndOfStream();
	}
	[Flags]
	internal enum PageFlags
	{
		None = 0,
		ContinuesPacket = 1,
		BeginningOfStream = 2,
		EndOfStream = 4
	}
}
