using System;
using System.Collections.Generic;
using System.Linq;

namespace D3Core;

public static class Slots
{
	public const int Backpack = 0;

	public const int Head = 1;

	public const int Torso = 2;

	public const int OffHand = 3;

	public const int MainHand = 4;

	public const int Hands = 5;

	public const int Waist = 6;

	public const int Feet = 7;

	public const int Shoulders = 8;

	public const int Legs = 9;

	public const int Bracers = 10;

	public const int RingRight = 11;

	public const int RingLeft = 12;

	public const int Neck = 13;

	public const int Stash = 17;

	public const int Socket = 47;

	public static readonly int[] HeroEquip = new int[13]
	{
		1, 8, 13, 2, 5, 10, 6, 9, 7, 12,
		11, 4, 3
	};

	public static readonly int[] VisualOrder = new int[8] { 1, 2, 7, 5, 4, 3, 8, 9 };

	public static int ToItemSlot(int slot)
	{
		return 272 + 16 * slot;
	}

	public static int FromItemSlot(int itemSlot)
	{
		return (itemSlot - 272) / 16;
	}

	public static string Name(int slot)
	{
		return slot switch
		{
			0 => "Backpack", 
			1 => "Head", 
			2 => "Chest", 
			3 => "Off-Hand", 
			4 => "Main Hand", 
			5 => "Hands", 
			6 => "Waist", 
			7 => "Feet", 
			8 => "Shoulders", 
			9 => "Legs", 
			10 => "Bracers", 
			11 => "Right Ring", 
			12 => "Left Ring", 
			13 => "Neck", 
			17 => "Stash", 
			47 => "Socket", 
			_ => (slot >= 64 && slot <= 77) ? ("Follower " + FollowerName(slot)) : $"Slot {slot}", 
		};
	}

	public static string FollowerName(int saveSlot)
	{
		return saveSlot switch
		{
			64 => "Off-Hand", 
			65 => "Main Hand", 
			66 => "Special", 
			67 => "Neck", 
			68 => "Ring", 
			69 => "Ring", 
			70 => "Head", 
			71 => "Chest", 
			72 => "Hands", 
			73 => "Waist", 
			74 => "Feet", 
			75 => "Shoulders", 
			76 => "Legs", 
			77 => "Bracers", 
			_ => $"Slot {saveSlot}", 
		};
	}

	public static IEnumerable<int> AllowedHeroSlots(ItemTypeDef t)
	{
		if (t == null)
		{
			return Array.Empty<int>();
		}
		return (from x in t.EffectiveSlots()
			where x >= 1 && x <= 13
			select x).ToList();
	}

	public static bool Fits(ItemDef d, int slot)
	{
		if (d?.Type == null)
		{
			return false;
		}
		if (slot == 12 || slot == 11)
		{
			return d.Type.IsA("Ring");
		}
		return AllowedHeroSlots(d.Type).Contains(slot);
	}
}
