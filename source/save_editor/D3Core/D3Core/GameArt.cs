using System;
using System.Collections.Generic;

namespace D3Core;

public sealed class GameArt : IDisposable
{
	private readonly CpkFileSystem _fs;

	private readonly GameData _gd;

	private readonly Dictionary<string, TexImage> _atlases = new Dictionary<string, TexImage>(StringComparer.OrdinalIgnoreCase);

	private readonly LinkedList<string> _lru = new LinkedList<string>();

	private readonly object _lock = new object();

	private static readonly Dictionary<int, (uint m, uint f)> Dolls = new Dictionary<int, (uint, uint)>
	{
		[HeroClasses.Barbarian] = (3156375060u, 1049434719u),
		[HeroClasses.DemonHunter] = (3940325059u, 72491726u),
		[HeroClasses.Monk] = (3149836967u, 2519386034u),
		[HeroClasses.WitchDoctor] = (3945116508u, 995412391u),
		[HeroClasses.Wizard] = (925584059u, 3956958518u),
		[HeroClasses.Crusader] = (2938183467u, 4160979722u),
		[HeroClasses.Necromancer] = (3305158655u, 2669524166u)
	};

	public const int DollLeft = 190;

	public static readonly Dictionary<int, (int x, int y, int w, int h)> DollBoxes = new Dictionary<int, (int, int, int, int)>
	{
		[1] = (115, 7, 64, 65),
		[8] = (33, 29, 64, 87),
		[13] = (199, 50, 52, 52),
		[2] = (106, 76, 81, 114),
		[6] = (106, 192, 81, 33),
		[5] = (7, 128, 64, 87),
		[10] = (223, 128, 64, 87),
		[12] = (19, 228, 40, 41),
		[11] = (235, 228, 40, 41),
		[9] = (115, 232, 64, 90),
		[4] = (7, 282, 64, 128),
		[3] = (223, 282, 64, 128),
		[7] = (115, 322, 64, 88)
	};

	public GameArt(string romfs, GameData gd)
	{
		_gd = gd;
		_fs = new CpkFileSystem(romfs, (string n) => n.Equals("ClientCommon", StringComparison.OrdinalIgnoreCase) || n.StartsWith("Patch", StringComparison.OrdinalIgnoreCase));
	}

	public void Dispose()
	{
		_fs.Dispose();
	}

	private TexImage Atlas(string name)
	{
		lock (_lock)
		{
			if (_atlases.TryGetValue(name, out var value))
			{
				_lru.Remove(name);
				_lru.AddFirst(name);
				return value;
			}
		}
		TexImage texImage = Tex.Decode(_fs.Read(name));
		lock (_lock)
		{
			_atlases[name] = texImage;
			_lru.AddFirst(name);
			while (_lru.Count > 40)
			{
				_atlases.Remove(_lru.Last.Value);
				_lru.RemoveLast();
			}
			return texImage;
		}
	}

	public TexImage Frame(uint hash)
	{
		if (hash == 0 || _gd.FrameByHash == null || !_gd.FrameByHash.TryGetValue(hash, out var value))
		{
			return null;
		}
		return Atlas(_gd.Atlases[value.Atlas])?.Crop(new TexFrame
		{
			U0 = value.U0,
			V0 = value.V0,
			U1 = value.U1,
			V1 = value.V1
		});
	}

	public TexImage Icon(ItemDef def, int heroClassGbid, bool female)
	{
		if (def?.Icons == null || def.Icons.Length < 16)
		{
			return null;
		}
		int num = HeroClasses.IconIndex(heroClassGbid);
		uint num2 = 0u;
		if (num >= 0)
		{
			num2 = ((female && def.Icons[num * 2 + 1] != 0) ? def.Icons[num * 2 + 1] : def.Icons[num * 2]);
		}
		int num3 = 0;
		while (num2 == 0 && num3 < 7)
		{
			num2 = def.Icons[num3 * 2];
			num3++;
		}
		return Frame(num2);
	}

	public TexImage Doll(int heroClassGbid, bool female)
	{
		if (!Dolls.TryGetValue(heroClassGbid, out (uint, uint) value))
		{
			return null;
		}
		uint hash;
		if (!female)
		{
			(hash, _) = value;
		}
		else
		{
			hash = value.Item2;
		}
		TexImage texImage = Frame(hash);
		return texImage?.Crop(190, 0, texImage.Width - 190, texImage.Height);
	}
}
