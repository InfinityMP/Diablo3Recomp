using System;

namespace D3Core;

public sealed class TexImage
{
	public int Width { get; init; }

	public int Height { get; init; }

	public byte[] Bgra { get; init; }

	public TexImage Crop(int x, int y, int w, int h)
	{
		x = Math.Clamp(x, 0, Width);
		y = Math.Clamp(y, 0, Height);
		w = Math.Clamp(w, 0, Width - x);
		h = Math.Clamp(h, 0, Height - y);
		byte[] array = new byte[w * h * 4];
		for (int i = 0; i < h; i++)
		{
			Buffer.BlockCopy(Bgra, ((y + i) * Width + x) * 4, array, i * w * 4, w * 4);
		}
		return new TexImage
		{
			Width = w,
			Height = h,
			Bgra = array
		};
	}

	public TexImage Crop(TexFrame f)
	{
		return Crop((int)Math.Round(f.U0 * (float)Width), (int)Math.Round(f.V0 * (float)Height), (int)Math.Round((f.U1 - f.U0) * (float)Width), (int)Math.Round((f.V1 - f.V0) * (float)Height));
	}
}
