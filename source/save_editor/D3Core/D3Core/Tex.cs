using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace D3Core;

public static class Tex
{
	private static uint U32(byte[] b, int o)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(o));
	}

	private static float F32(byte[] b, int o)
	{
		return BitConverter.ToSingle(b, o);
	}

	public static List<TexFrame> Frames(byte[] b)
	{
		List<TexFrame> list = new List<TexFrame>();
		if (b == null || b.Length < 560 || U32(b, 0) != 3735928559u)
		{
			return list;
		}
		int num = (int)U32(b, 544);
		int num2 = (int)(U32(b, 548) + 16);
		if (num <= 0 || num > 100000 || num2 <= 0 || num2 + num * 20 > b.Length)
		{
			return list;
		}
		for (int i = 0; i < num; i++)
		{
			int num3 = num2 + i * 20;
			list.Add(new TexFrame
			{
				Hash = U32(b, num3),
				U0 = F32(b, num3 + 4),
				V0 = F32(b, num3 + 8),
				U1 = F32(b, num3 + 12),
				V1 = F32(b, num3 + 16)
			});
		}
		return list;
	}

	public static (int w, int h) Size(byte[] b)
	{
		return (w: (int)U32(b, 36), h: (int)U32(b, 40));
	}

	public static TexImage Decode(byte[] b)
	{
		if (b == null || b.Length < 80 || U32(b, 0) != 3735928559u)
		{
			return null;
		}
		int num = (int)U32(b, 36);
		int num2 = (int)U32(b, 40);
		int num3 = (int)(U32(b, 64) + 16);
		if (num <= 0 || num2 <= 0 || num > 8192 || num2 > 8192 || num3 + 96 > b.Length)
		{
			return null;
		}
		if (U32(b, num3) != 1316374084 || U32(b, num3 + 16) != 1316373064)
		{
			return null;
		}
		uint num4 = U32(b, num3 + 80);
		int start = num3 + 512;
		int num5;
		int num6;
		int num7;
		switch (num4)
		{
		case 66u:
			num5 = (num6 = 4);
			num7 = 8;
			break;
		case 67u:
		case 68u:
			num5 = (num6 = 4);
			num7 = 16;
			break;
		case 37u:
			num5 = (num6 = 1);
			num7 = 4;
			break;
		case 1u:
			num5 = (num6 = 1);
			num7 = 1;
			break;
		default:
			return null;
		}
		int num8 = (num + num5 - 1) / num5;
		int num9 = (num2 + num6 - 1) / num6;
		byte[] array = Deswizzle(b, start, num8, num9, num7, BlockHeightLog2(num9));
		byte[] array2 = new byte[num * num2 * 4];
		if (num7 == 4 && num5 == 1)
		{
			for (int i = 0; i < num * num2; i++)
			{
				array2[i * 4] = array[i * 4 + 2];
				array2[i * 4 + 1] = array[i * 4 + 1];
				array2[i * 4 + 2] = array[i * 4];
				array2[i * 4 + 3] = array[i * 4 + 3];
			}
		}
		else if (num7 == 1 && num5 == 1)
		{
			for (int j = 0; j < num * num2; j++)
			{
				array2[j * 4] = (array2[j * 4 + 1] = (array2[j * 4 + 2] = array[j]));
				array2[j * 4 + 3] = byte.MaxValue;
			}
		}
		else
		{
			Span<byte> outp = stackalloc byte[64];
			for (int k = 0; k < num9; k++)
			{
				for (int l = 0; l < num8; l++)
				{
					int s = (k * num8 + l) * num7;
					DecodeBlock(array, s, num4, outp);
					for (int m = 0; m < 4; m++)
					{
						int num10 = k * 4 + m;
						if (num10 >= num2)
						{
							break;
						}
						for (int n = 0; n < 4; n++)
						{
							int num11 = l * 4 + n;
							if (num11 >= num)
							{
								break;
							}
							int num12 = (num10 * num + num11) * 4;
							int num13 = (m * 4 + n) * 4;
							array2[num12] = outp[num13 + 2];
							array2[num12 + 1] = outp[num13 + 1];
							array2[num12 + 2] = outp[num13];
							array2[num12 + 3] = outp[num13 + 3];
						}
					}
				}
			}
		}
		return new TexImage
		{
			Width = num,
			Height = num2,
			Bgra = array2
		};
	}

	private static int BlockHeightLog2(int heightInBlocks)
	{
		int num = (heightInBlocks + 7) / 8;
		int i;
		for (i = 0; 3 << i <= 2 * num && i < 4; i++)
		{
		}
		return i;
	}

	private static byte[] Deswizzle(byte[] src, int start, int wb, int hb, int bpb, int bhLog2)
	{
		int num = wb * bpb;
		int num2 = (num + 63) / 64;
		int num3 = 1 << bhLog2;
		byte[] array = new byte[num * hb];
		for (int i = 0; i < hb; i++)
		{
			int num4 = i >> 3;
			int num5 = num4 >> bhLog2;
			int num6 = num4 & (num3 - 1);
			int num7 = i & 7;
			long num8 = (long)num5 * (long)num2 * (512L << bhLog2) + (long)num6 * 512L;
			for (int j = 0; j < num; j += 16)
			{
				int num9 = j >> 6;
				int num10 = j & 0x3F;
				long num11 = start + num8 + num9 * (512L << bhLog2) + ((num10 >> 5 << 8) | (num7 >> 1 << 6) | (((num10 >> 4) & 1) << 5) | ((num7 & 1) << 4));
				int num12 = Math.Min(16, num - j);
				if (num11 + num12 <= src.Length)
				{
					Buffer.BlockCopy(src, (int)num11, array, i * num + j, num12);
				}
			}
		}
		return array;
	}

	private static void DecodeBlock(byte[] d, int s, uint fmt, Span<byte> outp)
	{
		if (s + ((fmt == 66) ? 8 : 16) > d.Length)
		{
			outp.Clear();
			return;
		}
		if (fmt == 66)
		{
			Colour(d, s, outp, always4: false);
			return;
		}
		Colour(d, s + 8, outp, always4: true);
		if (fmt == 67)
		{
			for (int i = 0; i < 16; i++)
			{
				int num = (d[s + i / 2] >> 4 * (i & 1)) & 0xF;
				outp[i * 4 + 3] = (byte)(num * 17);
			}
			return;
		}
		int num2 = d[s];
		int num3 = d[s + 1];
		ulong num4 = 0uL;
		for (int j = 0; j < 6; j++)
		{
			num4 |= (ulong)d[s + 2 + j] << 8 * j;
		}
		Span<int> span = stackalloc int[8];
		span[0] = num2;
		span[1] = num3;
		if (num2 > num3)
		{
			for (int k = 1; k < 7; k++)
			{
				span[k + 1] = ((7 - k) * num2 + k * num3) / 7;
			}
		}
		else
		{
			for (int l = 1; l < 5; l++)
			{
				span[l + 1] = ((5 - l) * num2 + l * num3) / 5;
			}
			span[6] = 0;
			span[7] = 255;
		}
		for (int m = 0; m < 16; m++)
		{
			outp[m * 4 + 3] = (byte)span[(int)((num4 >> 3 * m) & 7)];
		}
	}

	private static void Colour(byte[] d, int s, Span<byte> outp, bool always4)
	{
		int num = d[s] | (d[s + 1] << 8);
		int num2 = d[s + 2] | (d[s + 3] << 8);
		uint num3 = (uint)(d[s + 4] | (d[s + 5] << 8) | (d[s + 6] << 16) | (d[s + 7] << 24));
		Span<int> span = stackalloc int[4];
		Span<int> span2 = stackalloc int[4];
		Span<int> span3 = stackalloc int[4];
		Span<int> span4 = stackalloc int[4];
		span[0] = ((num >> 11) & 0x1F) * 255 / 31;
		span2[0] = ((num >> 5) & 0x3F) * 255 / 63;
		span3[0] = (num & 0x1F) * 255 / 31;
		span4[0] = 255;
		span[1] = ((num2 >> 11) & 0x1F) * 255 / 31;
		span2[1] = ((num2 >> 5) & 0x3F) * 255 / 63;
		span3[1] = (num2 & 0x1F) * 255 / 31;
		span4[1] = 255;
		if (always4 || num > num2)
		{
			span[2] = (2 * span[0] + span[1]) / 3;
			span2[2] = (2 * span2[0] + span2[1]) / 3;
			span3[2] = (2 * span3[0] + span3[1]) / 3;
			span4[2] = 255;
			span[3] = (span[0] + 2 * span[1]) / 3;
			span2[3] = (span2[0] + 2 * span2[1]) / 3;
			span3[3] = (span3[0] + 2 * span3[1]) / 3;
			span4[3] = 255;
		}
		else
		{
			span[2] = (span[0] + span[1]) / 2;
			span2[2] = (span2[0] + span2[1]) / 2;
			span3[2] = (span3[0] + span3[1]) / 2;
			span4[2] = 255;
			span[3] = (span2[3] = (span3[3] = 0));
			span4[3] = 0;
		}
		for (int i = 0; i < 16; i++)
		{
			int index = (int)((num3 >> 2 * i) & 3);
			outp[i * 4] = (byte)span[index];
			outp[i * 4 + 1] = (byte)span2[index];
			outp[i * 4 + 2] = (byte)span3[index];
			outp[i * 4 + 3] = (byte)span4[index];
		}
	}
}
