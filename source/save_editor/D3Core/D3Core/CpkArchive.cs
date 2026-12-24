using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Text;

namespace D3Core;

public sealed class CpkArchive : IDisposable
{
	public sealed record Entry(string Name, long Size, long Offset);

	private sealed class BitReader
	{
		private readonly byte[] _b;

		public BitReader(byte[] b)
		{
			_b = b;
		}

		public ulong Read(long bitPos, int n)
		{
			ulong num = 0uL;
			for (int i = 0; i < n; i++)
			{
				long num2 = bitPos + i;
				int num3 = (_b[num2 >> 3] >> 7 - (int)(num2 & 7)) & 1;
				num = (num << 1) | (uint)num3;
			}
			return num;
		}
	}

	private readonly MemoryMappedFile _mmf;

	private readonly MemoryMappedViewAccessor _view;

	private readonly long _len;

	private int _readSector;

	private int _compSector;

	private int _fmtConst;

	private long _firstSec;

	private long[] _cs2do = Array.Empty<long>();

	private int _compSectorCount;

	private static readonly byte[] CipherKey = BitConverter.GetBytes(9744356815022446433uL);

	private readonly Dictionary<int, byte[]> _cache = new Dictionary<int, byte[]>();

	public string Path { get; }

	public Dictionary<string, Entry> Entries { get; } = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

	public CpkArchive(string path)
	{
		Path = path;
		_len = new FileInfo(path).Length;
		_mmf = MemoryMappedFile.CreateFromFile(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), null, 0L, MemoryMappedFileAccess.Read, HandleInheritability.None, leaveOpen: false);
		_view = _mmf.CreateViewAccessor(0L, 0L, MemoryMappedFileAccess.Read);
		Parse();
	}

	public void Dispose()
	{
		_view.Dispose();
		_mmf.Dispose();
	}

	private uint U32(long o)
	{
		return _view.ReadUInt32(o);
	}

	private ulong U64(long o)
	{
		return _view.ReadUInt64(o);
	}

	private ushort U16(long o)
	{
		return _view.ReadUInt16(o);
	}

	private byte[] Bytes(long o, int n)
	{
		byte[] array = new byte[n];
		_view.ReadArray(o, array, 0, n);
		return array;
	}

	public static ulong Fnv64(string name)
	{
		ulong num = 14695981039346656037uL;
		string text = name.ToLowerInvariant();
		foreach (char c in text)
		{
			byte b = (byte)((c < '\u0080') ? ((byte)c) : 63);
			num = 1099511628211L * (num ^ b);
		}
		return num;
	}

	private void Parse()
	{
		if (U32(0L) != 2712847316u)
		{
			throw new InvalidDataException("Not a CPK archive: " + Path);
		}
		uint num = U32(4L);
		if (num != 7)
		{
			throw new InvalidDataException($"Unsupported CPK version {num}: {Path}");
		}
		ulong num2 = U64(8L);
		_fmtConst = (int)U32(16L);
		int num3 = (int)U32(20L);
		int num4 = (int)U32(24L);
		uint num5 = U32(28L);
		int num6 = (int)U32(32L);
		int num7 = (int)U32(36L);
		int num8 = (int)U32(40L);
		int num9 = (int)U32(44L);
		int num10 = (int)U32(48L);
		int num11 = (int)U32(52L);
		_readSector = (int)U32(60L);
		_compSector = (int)U32(64L);
		if (num3 == 0)
		{
			return;
		}
		int num12 = 64 + num6 + num7 + num8;
		long num13 = ((long)num3 * (long)num12 + 7) / 8;
		BitReader bitReader = new BitReader(Bytes(72L, (int)num13));
		(ulong, long, int, int)[] array = new (ulong, long, int, int)[num3];
		for (int i = 0; i < num3; i++)
		{
			long num14 = (long)i * (long)num12;
			ulong item = bitReader.Read(num14, 64);
			num14 += 64;
			long item2 = (long)bitReader.Read(num14, num6);
			num14 += num6;
			int item3 = (int)bitReader.Read(num14, num7);
			num14 += num7;
			int item4 = (int)bitReader.Read(num14, num8);
			array[i] = (item, item2, item3, item4);
		}
		long num15 = 72 + num13;
		long num16 = ((long)num9 * (long)num4 + 7) / 8;
		BitReader bitReader2 = new BitReader(Bytes(num15, (int)num16));
		long[] array2 = new long[num4];
		for (int j = 0; j < num4; j++)
		{
			array2[j] = (long)bitReader2.Read((long)j * (long)num9, num9);
		}
		num15 += num16;
		if (_fmtConst == 10)
		{
			_firstSec = num5;
		}
		else
		{
			_firstSec = (_readSector * num5) & 0xFFFF0000u;
			if (_firstSec % _readSector != 0L)
			{
				_firstSec += _readSector;
			}
		}
		_compSectorCount = (int)Math.Max(0L, (_compSector + _len - 1 - _firstSec) / _compSector);
		long num17 = ((long)_compSectorCount * (long)num10 + 7) / 8;
		BitReader bitReader3 = new BitReader(Bytes(num15, (int)num17));
		_cs2do = new long[_compSectorCount];
		for (int k = 0; k < _compSectorCount; k++)
		{
			_cs2do[k] = (long)bitReader3.Read((long)k * (long)num10, num10);
		}
		num15 += num17;
		int num18 = ((num11 > 0) ? num11 : HighestBit(_compSectorCount));
		long num19 = ((long)num2 + (long)_compSector - 1) / _compSector;
		num15 += (num18 * num19 + 7) / 8;
		uint[] array3 = new uint[num3];
		for (int l = 0; l < num3; l++)
		{
			array3[l] = U32(num15 + (long)l * 4L);
		}
		num15 += (long)num3 * 4L;
		long num20 = num15;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>(num3);
		for (int m = 0; m < num3; m++)
		{
			dictionary[array[m].Item1] = m;
		}
		StringBuilder stringBuilder = new StringBuilder();
		uint[] array4 = array3;
		foreach (uint num21 in array4)
		{
			stringBuilder.Clear();
			long num22 = num20 + num21;
			while (num22 < _len)
			{
				byte b = _view.ReadByte(num22++);
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
			}
			string text = stringBuilder.ToString();
			if (dictionary.TryGetValue(Fnv64(text), out var value))
			{
				(ulong, long, int, int) tuple = array[value];
				long offset = ((tuple.Item3 > 0 && tuple.Item4 < array2.Length) ? array2[tuple.Item4] : 0);
				Entries[text] = new Entry(text, tuple.Item2, offset);
			}
		}
	}

	private static int HighestBit(long u)
	{
		int num = 0;
		while (u != 0L)
		{
			u >>= 1;
			num++;
		}
		return num;
	}

	private byte[] DecompressSector(int idx)
	{
		long num = _firstSec + (long)idx * (long)_compSector;
		long num2 = Math.Min(num + _compSector, _len);
		long num3 = num;
		if (idx == 0 && num2 - num3 >= 6 && U16(num3) == 0 && U16(num3 + 2) == 0 && U16(num3 + 4) == 0)
		{
			num3 += 6;
		}
		MemoryStream memoryStream = new MemoryStream();
		while (num3 + 6 <= num2)
		{
			int num4 = U16(num3);
			int num5 = U16(num3 + 2);
			int num6 = U16(num3 + 4);
			if (num6 == 0)
			{
				break;
			}
			bool flag = (num6 & 0x8000) != 0;
			int num7 = num6 & 0x7FFF;
			int num8 = (num5 << 16) | num4;
			long num9 = num3 + 6;
			long num10 = num9 + num7;
			if (num10 > num2)
			{
				break;
			}
			byte[] array = Bytes(num9, num7);
			if (flag)
			{
				byte[] array2 = new byte[num7];
				for (int i = 0; i < num7; i++)
				{
					array2[i] = (byte)(array[i] ^ ((i < 8) ? CipherKey[i] : array[i - 8]));
				}
				array = array2;
			}
			byte[] buffer = new byte[num8];
			int j = 0;
			try
			{
				using ZLibStream zLibStream = new ZLibStream(new MemoryStream(array), CompressionMode.Decompress);
				int num11;
				for (; j < num8; j += num11)
				{
					num11 = zLibStream.Read(buffer, j, num8 - j);
					if (num11 <= 0)
					{
						break;
					}
				}
			}
			catch (InvalidDataException)
			{
			}
			memoryStream.Write(buffer, 0, num8);
			num3 = num10;
		}
		return memoryStream.ToArray();
	}

	private byte[] Sector(int i)
	{
		if (_cache.TryGetValue(i, out var value))
		{
			return value;
		}
		if (_cache.Count > 32)
		{
			_cache.Clear();
		}
		return _cache[i] = DecompressSector(i);
	}

	public byte[] Read(Entry e)
	{
		byte[] array = new byte[e.Size];
		long offset = e.Offset;
		long num = e.Offset + e.Size;
		int i = Array.BinarySearch(_cs2do, offset);
		if (i < 0)
		{
			i = ~i - 1;
		}
		if (i < 0)
		{
			i = 0;
		}
		for (; i < _compSectorCount && _cs2do[i] < num; i++)
		{
			byte[] array2 = Sector(i);
			long num2 = _cs2do[i];
			long num3 = Math.Max(num2, offset);
			long num4 = Math.Min(num2 + array2.Length, num);
			if (num3 < num4)
			{
				Buffer.BlockCopy(array2, (int)(num3 - num2), array, (int)(num3 - offset), (int)(num4 - num3));
			}
		}
		return array;
	}
}
