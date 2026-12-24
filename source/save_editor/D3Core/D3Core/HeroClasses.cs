using System.Linq;

namespace D3Core;

public static class HeroClasses
{
	public sealed record Info(int Gbid, string Name, uint Mask);

	public static readonly Info[] All = new Info[7]
	{
		new Info(GameData.Gbid("Barbarian"), "Barbarian", 256u),
		new Info(GameData.Gbid("Wizard"), "Wizard", 512u),
		new Info(GameData.Gbid("WitchDoctor"), "Witch Doctor", 1024u),
		new Info(GameData.Gbid("DemonHunter"), "Demon Hunter", 2048u),
		new Info(GameData.Gbid("Monk"), "Monk", 8192u),
		new Info(GameData.Gbid("Crusader"), "Crusader", 131072u),
		new Info(GameData.Gbid("Necromancer"), "Necromancer", 1048576u)
	};

	public static readonly int Barbarian = GameData.Gbid("Barbarian");

	public static readonly int Wizard = GameData.Gbid("Wizard");

	public static readonly int WitchDoctor = GameData.Gbid("WitchDoctor");

	public static readonly int DemonHunter = GameData.Gbid("DemonHunter");

	public static readonly int Monk = GameData.Gbid("Monk");

	public static readonly int Crusader = GameData.Gbid("Crusader");

	public static readonly int Necromancer = GameData.Gbid("Necromancer");

	public static Info ByGbid(int g)
	{
		return All.FirstOrDefault((Info c) => c.Gbid == g);
	}

	public static int IconIndex(int g)
	{
		if (g != DemonHunter)
		{
			if (g != Barbarian)
			{
				if (g != Wizard)
				{
					if (g != WitchDoctor)
					{
						if (g != Monk)
						{
							if (g != Crusader)
							{
								if (g != Necromancer)
								{
									return -1;
								}
								return 6;
							}
							return 5;
						}
						return 4;
					}
					return 3;
				}
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public static string Name(int g)
	{
		return ByGbid(g)?.Name ?? $"Class {g}";
	}

	public static bool CanUse(ItemDef d, int classGbid)
	{
		Info info = ByGbid(classGbid);
		if (info == null || d?.Type == null)
		{
			return true;
		}
		uint num = d.Type.EffectiveClassMask();
		if (num != 0)
		{
			return (num & info.Mask) != 0;
		}
		return true;
	}
}
