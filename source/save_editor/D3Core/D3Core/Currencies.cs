using System.Linq;

namespace D3Core;

public static class Currencies
{
	public static readonly (int Id, string Name)[] All = new (int, string)[12]
	{
		(0, "Gold"),
		(1, "Blood Shards"),
		(3, "Reusable Parts"),
		(4, "Arcane Dust"),
		(5, "Veiled Crystals"),
		(6, "Death's Breath"),
		(7, "Forgotten Souls"),
		(8, "Khanduran Runes"),
		(9, "Caldeum Nightshade"),
		(10, "Arreat War Tapestries"),
		(11, "Corrupted Angel Flesh"),
		(12, "Westmarch Holy Water")
	};

	public static string Name(int id)
	{
		return All.FirstOrDefault(((int Id, string Name) c) => c.Id == id).Name ?? $"Other currency {id}";
	}
}
