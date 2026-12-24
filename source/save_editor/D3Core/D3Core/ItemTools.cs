using System;
using System.Collections.Generic;
using System.Linq;
using D3.Account;
using D3.AttributeSerializer;
using D3.CosmeticItems;
using D3.GameBalance;
using D3.Hero;
using D3.ItemCrafting;
using D3.Items;
using D3.OnlineService;

namespace D3Core;

public static class ItemTools
{
	private static readonly Random Rng = new Random();

	public const int BackpackSize = 60;

	public const int StashSlotsKey = -4096;

	public const int DefaultStashSlots = 20;

	public const int MaxStashSlots = 420;

	public static HashSet<(ulong, ulong)> UsedIds(SaveSet s)
	{
		HashSet<(ulong, ulong)> hashSet = new HashSet<(ulong, ulong)>();
		foreach (SavedItem item in s.AllItems())
		{
			hashSet.Add((item.Id.IdHigh, item.Id.IdLow));
			if (item.Generator == null)
			{
				continue;
			}
			foreach (EmbeddedGenerator content in item.Generator.Contents)
			{
				hashSet.Add((content.Id.IdHigh, content.Id.IdLow));
			}
		}
		return hashSet;
	}

	public static ItemId NewId(HashSet<(ulong, ulong)> used)
	{
		ulong num;
		do
		{
			num = (ulong)Rng.NextInt64(268435456L, 2147483647L);
		}
		while (!used.Add((1uL, num)));
		return new ItemId
		{
			IdHigh = 1uL,
			IdLow = num
		};
	}

	public static string Name(GameData gd, SavedItem it)
	{
		if (it?.Generator != null)
		{
			return gd.ItemName(it.Generator.GbHandle.Gbid);
		}
		return "";
	}

	public static ItemDef Def(GameData gd, SavedItem it)
	{
		if (it?.Generator != null)
		{
			return gd.ItemByGbid.GetValueOrDefault(it.Generator.GbHandle.Gbid);
		}
		return null;
	}

	public static bool IsTall(ItemDef d)
	{
		ItemTypeDef itemTypeDef = d?.Type;
		if (itemTypeDef == null)
		{
			return false;
		}
		if (itemTypeDef.IsA("Ring") || itemTypeDef.IsA("Amulet") || itemTypeDef.IsA("Belt") || itemTypeDef.IsA("Socketable") || itemTypeDef.IsA("Utility") || itemTypeDef.IsA("CraftingReagent") || itemTypeDef.IsA("Quest") || itemTypeDef.IsA("Collectible") || itemTypeDef.IsA("Ornament") || itemTypeDef.IsA("CraftingPlan") || itemTypeDef.IsA("Junk") || itemTypeDef.IsA("Book") || itemTypeDef.IsA("FollowerSpecial"))
		{
			return false;
		}
		if (!itemTypeDef.IsA("Weapon") && !itemTypeDef.IsA("Armor"))
		{
			return itemTypeDef.IsA("Offhand");
		}
		return true;
	}

	public static ItemList Items(D3.Hero.SavedDefinition h)
	{
		return h.Items ?? (h.Items = new ItemList());
	}

	public static SavedItem Equipped(D3.Hero.SavedDefinition h, int slot)
	{
		return h.Items?.Items.FirstOrDefault((SavedItem i) => i.ItemSlot == Slots.ToItemSlot(slot) && i.HirelingClass == 0);
	}

	public static IEnumerable<SavedItem> SocketItems(ItemList list, SavedItem parent)
	{
		return list.Items.Where((SavedItem i) => i.ItemSlot == Slots.ToItemSlot(47) && i.SocketId != null && i.SocketId.IdHigh == parent.Id.IdHigh && i.SocketId.IdLow == parent.Id.IdLow).ToList();
	}

	public static int FreeSquare(ItemList list, int itemSlot, int capacity)
	{
		HashSet<int> hashSet = (from i in list.Items
			where i.ItemSlot == itemSlot && i.HirelingClass == 0
			select i.SquareIndex).ToHashSet();
		for (int num = 0; num < capacity; num++)
		{
			if (!hashSet.Contains(num))
			{
				return num;
			}
		}
		return -1;
	}

	public static int FreeBackpackSquare(GameData gd, D3.Hero.SavedDefinition h, ItemDef d)
	{
		return FreeSquare(Items(h), Slots.ToItemSlot(0), 60);
	}

	public static int StashSize(AccountPartition p)
	{
		SavedAttribute savedAttribute = p?.SavedAttributes?.Attributes.FirstOrDefault((SavedAttribute x) => x.Key == -4096);
		if (savedAttribute == null || savedAttribute.Value <= 0)
		{
			return 20;
		}
		return savedAttribute.Value;
	}

	public static void SetStashSize(AccountPartition p, int slots)
	{
		if (p.SavedAttributes == null)
		{
			SavedAttributes savedAttributes = (p.SavedAttributes = new SavedAttributes());
		}
		SavedAttribute savedAttribute = p.SavedAttributes.Attributes.FirstOrDefault((SavedAttribute x) => x.Key == -4096);
		if (savedAttribute == null)
		{
			p.SavedAttributes.Attributes.Add(new SavedAttribute
			{
				Key = -4096,
				Value = slots
			});
		}
		else
		{
			savedAttribute.Value = slots;
		}
	}

	public static int StashCount(AccountPartition p)
	{
		int? num;
		if (p == null)
		{
			num = null;
		}
		else
		{
			ItemList items = p.Items;
			num = ((items != null) ? new int?(Enumerable.Count(items.Items, (SavedItem i) => i.ItemSlot == Slots.ToItemSlot(17))) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public static int FreeStashSquare(AccountPartition p)
	{
		return FreeSquare(p.Items ?? (p.Items = new ItemList()), Slots.ToItemSlot(17), StashSize(p));
	}

	public static void Transmog(SaveSet s, AccountPartition p, SavedItem it, int lookGbid)
	{
		it.Generator.TransmogGbid = lookGbid;
		UnlockLook(s, p, lookGbid);
	}

	public static void UnlockLook(SaveSet s, AccountPartition p, int gbid)
	{
		if (p != null)
		{
			CrafterSavedData crafterSavedData;
			if (p.CrafterData == null)
			{
				crafterSavedData = (p.CrafterData = new CrafterSavedData());
			}
			crafterSavedData = p.CrafterData;
			if (crafterSavedData.TransmogData == null)
			{
				BitPackedGbidArray bitPackedGbidArray = (crafterSavedData.TransmogData = new BitPackedGbidArray());
			}
			if (!p.CrafterData.TransmogData.Elements.Contains(gbid))
			{
				p.CrafterData.TransmogData.Elements.Add(gbid);
			}
		}
	}

	public static bool Equip(GameData gd, D3.Hero.SavedDefinition h, SavedItem item, int slot, AccountPartition stash = null)
	{
		string oldWent;
		return Equip(gd, h, item, slot, stash, out oldWent);
	}

	public static bool Equip(GameData gd, D3.Hero.SavedDefinition h, SavedItem item, int slot, AccountPartition stash, out string oldWent)
	{
		oldWent = null;
		SavedItem savedItem = Equipped(h, slot);
		int itemSlot = item.ItemSlot;
		int squareIndex = item.SquareIndex;
		bool flag = item.HirelingClass == 0 && Enumerable.Contains(Slots.HeroEquip, Slots.FromItemSlot(itemSlot));
		bool flag2 = ((savedItem != null && savedItem != item) & flag) && Slots.Fits(Def(gd, savedItem), Slots.FromItemSlot(itemSlot));
		List<SavedItem> list = new List<SavedItem>();
		if (savedItem != null && savedItem != item && !flag2)
		{
			list.Add(savedItem);
		}
		if (slot == 4 && Is2H(Def(gd, item)) && Def(gd, item)?.Type?.IsA("Bow") != true && HeroClasses.ByGbid(h.Digest.GbidClass)?.Name != "Barbarian")
		{
			SavedItem savedItem2 = Equipped(h, 3);
			if (savedItem2 != null && savedItem2 != item)
			{
				list.Add(savedItem2);
			}
		}
		int num = FreeCount(Items(h), Slots.ToItemSlot(0), 60) + ((itemSlot == Slots.ToItemSlot(0)) ? 1 : 0);
		int num2;
		if (stash != null)
		{
			num2 = FreeCount(stash.Items ?? (stash.Items = new ItemList()), Slots.ToItemSlot(17), StashSize(stash));
		}
		else
		{
			num2 = 0;
		}
		int num3 = num2;
		if (list.Count > num + num3)
		{
			oldWent = "full";
			return false;
		}
		item.ItemSlot = Slots.ToItemSlot(slot);
		item.SquareIndex = 0;
		item.HirelingClass = 0;
		if (flag2)
		{
			savedItem.ItemSlot = itemSlot;
			savedItem.SquareIndex = squareIndex;
			oldWent = "swapped";
		}
		foreach (SavedItem item2 in list)
		{
			string text = PutAway(gd, h, item2, stash);
			if (oldWent == null || text == "stash")
			{
				oldWent = text;
			}
		}
		RefreshVisuals(gd, h);
		return true;
	}

	private static int FreeCount(ItemList list, int itemSlot, int capacity)
	{
		HashSet<int> busy = (from i in list.Items
			where i.ItemSlot == itemSlot && i.HirelingClass == 0
			select i.SquareIndex).ToHashSet();
		return Enumerable.Range(0, Math.Max(0, capacity)).Count((int sq) => !busy.Contains(sq));
	}

	private static string PutAway(GameData gd, D3.Hero.SavedDefinition h, SavedItem it, AccountPartition stash)
	{
		ItemList itemList = Items(h);
		int num = FreeBackpackSquare(gd, h, Def(gd, it));
		if (num >= 0)
		{
			it.ItemSlot = Slots.ToItemSlot(0);
			it.SquareIndex = num;
			return "backpack";
		}
		int num2 = ((stash == null) ? (-1) : FreeStashSquare(stash));
		if (num2 >= 0)
		{
			Move(itemList, stash.Items, it, Slots.ToItemSlot(17), num2);
			return "stash";
		}
		return null;
	}

	public static bool CanWear(ItemDef d, int slot, int classGbid, out string why)
	{
		why = null;
		if (d?.Type == null)
		{
			return true;
		}
		if (slot != 3)
		{
			return true;
		}
		if (!HeroClasses.CanUse(d, classGbid))
		{
			why = $"A {HeroClasses.Name(classGbid)} can't use {d.Display}.";
			return false;
		}
		if (!d.Type.IsA("Weapon"))
		{
			return true;
		}
		if (!Is2H(d))
		{
			bool num;
			if (classGbid != HeroClasses.DemonHunter)
			{
				if (classGbid == HeroClasses.Barbarian)
				{
					goto IL_00c0;
				}
				num = classGbid == HeroClasses.Monk;
			}
			else
			{
				num = d.Type.IsA("HandXbow");
			}
			if (num)
			{
				goto IL_00c0;
			}
		}
		int num2 = 0;
		goto IL_00cd;
		IL_0115:
		return (byte)num2 != 0;
		IL_00c0:
		num2 = (Slots.Fits(d, 3) ? 1 : 0);
		if (num2 == 0)
		{
			goto IL_00cd;
		}
		goto IL_0115;
		IL_00cd:
		object obj;
		if (classGbid == HeroClasses.DemonHunter)
		{
			obj = "A Demon Hunter only wears a hand crossbow (or a quiver) in the off-hand.";
		}
		else
		{
			obj = ((classGbid == HeroClasses.Barbarian || classGbid == HeroClasses.Monk) ? (d.Display + " is a two-handed weapon: it can't go in the off-hand.") : ("A " + HeroClasses.Name(classGbid) + " can't wear a weapon in the off-hand: the game would leave the slot empty."));
		}
		why = (string)obj;
		goto IL_0115;
	}

	public static bool Is2H(ItemDef d)
	{
		List<int> list = d?.Type?.EffectiveSlots().ToList();
		if (list != null && d.Type.IsA("Weapon") && !list.Contains(21))
		{
			return list.Contains(22);
		}
		return false;
	}

	public static void Unequip(GameData gd, D3.Hero.SavedDefinition h, int slot)
	{
		SavedItem savedItem = Equipped(h, slot);
		if (savedItem != null)
		{
			int num = FreeBackpackSquare(gd, h, Def(gd, savedItem));
			if (num < 0)
			{
				throw new InvalidOperationException("The backpack is full.");
			}
			savedItem.ItemSlot = Slots.ToItemSlot(0);
			savedItem.SquareIndex = num;
			RefreshVisuals(gd, h);
		}
	}

	public static void RefreshVisuals(GameData gd, D3.Hero.SavedDefinition h)
	{
		VisualEquipment visualEquipment = h.Digest?.VisualEquipment;
		if (visualEquipment == null)
		{
			return;
		}
		while (visualEquipment.VisualItem.Count < Slots.VisualOrder.Length)
		{
			visualEquipment.VisualItem.Add(new VisualItem());
		}
		for (int i = 0; i < Slots.VisualOrder.Length; i++)
		{
			SavedItem savedItem = Equipped(h, Slots.VisualOrder[i]);
			VisualItem visualItem = visualEquipment.VisualItem[i];
			if (savedItem?.Generator == null)
			{
				visualItem.Gbid = -1;
				visualItem.DyeType = 0;
				visualItem.ItemEffectType = 0;
				visualItem.EffectLevel = -1;
				visualItem.ClearGbid();
				visualItem.ClearDyeType();
				visualItem.ClearItemEffectType();
				visualItem.ClearEffectLevel();
			}
			else
			{
				Generator generator = savedItem.Generator;
				visualItem.Gbid = ((generator.HasTransmogGbid && generator.TransmogGbid != -1) ? generator.TransmogGbid : generator.GbHandle.Gbid);
				if (generator.DyeType != 0)
				{
					visualItem.DyeType = (int)generator.DyeType;
				}
				else
				{
					visualItem.ClearDyeType();
				}
			}
		}
	}

	public static SavedItem Create(GameData gd, SaveSet s, ItemDef def, uint seasonCreated)
	{
		HashSet<(ulong, ulong)> used = UsedIds(s);
		bool flag = def.Quality >= 9 || def.Name.Contains("Unique", StringComparison.OrdinalIgnoreCase);
		bool flag2 = def.Type != null && (def.Type.IsA("Weapon") || def.Type.IsA("Armor") || def.Type.IsA("Jewelry") || def.Type.IsA("Offhand"));
		Generator generator = new Generator
		{
			Seed = (uint)Rng.NextInt64(1L, 4294967295L),
			GbHandle = new Handle
			{
				GameBalanceType = 2,
				Gbid = def.Gbid
			},
			Flags = 43273u,
			Durability = (flag2 ? 400u : 0u),
			StackSize = (ulong)((!flag2) ? 1 : 0),
			ItemQualityLevel = (flag ? 9 : ((!flag2) ? 1 : 7))
		};
		if (flag2)
		{
			generator.MaxDurability = 400u;
		}
		if (flag & flag2)
		{
			generator.LegendaryItemLevel = 70u;
		}
		if (seasonCreated != 0)
		{
			generator.SeasonCreated = seasonCreated;
		}
		return new SavedItem
		{
			Id = NewId(used),
			HirelingClass = 0,
			ItemSlot = Slots.ToItemSlot(0),
			SquareIndex = 0,
			UsedSocketCount = 0u,
			Generator = generator
		};
	}

	public static SavedItem Clone(SaveSet s, ItemList fromList, SavedItem it, out List<SavedItem> sockets)
	{
		HashSet<(ulong, ulong)> used = UsedIds(s);
		SavedItem savedItem = it.Clone();
		savedItem.Id = NewId(used);
		savedItem.Generator.Seed = (uint)Rng.NextInt64(1L, 4294967295L);
		sockets = new List<SavedItem>();
		List<SavedItem> source = ((fromList == null) ? new List<SavedItem>() : SocketItems(fromList, it).ToList());
		foreach (EmbeddedGenerator content in savedItem.Generator.Contents)
		{
			ItemId oldId = content.Id;
			ItemId itemId = NewId(used);
			SavedItem savedItem2 = source.FirstOrDefault((SavedItem x) => x.Id.IdHigh == oldId.IdHigh && x.Id.IdLow == oldId.IdLow);
			content.Id = itemId;
			if (savedItem2 != null)
			{
				SavedItem savedItem3 = savedItem2.Clone();
				savedItem3.Id = itemId.Clone();
				savedItem3.SocketId = savedItem.Id.Clone();
				sockets.Add(savedItem3);
			}
		}
		return savedItem;
	}

	public static void Move(ItemList from, ItemList to, SavedItem it, int itemSlot, int square, int hireling = 0)
	{
		List<SavedItem> list = SocketItems(from, it).ToList();
		from.Items.Remove(it);
		foreach (SavedItem item in list)
		{
			from.Items.Remove(item);
		}
		it.ItemSlot = itemSlot;
		it.SquareIndex = square;
		it.HirelingClass = hireling;
		to.Items.Add(it);
		foreach (SavedItem item2 in list)
		{
			to.Items.Add(item2);
		}
	}

	public static void Remove(ItemList from, SavedItem it)
	{
		foreach (SavedItem item in SocketItems(from, it).ToList())
		{
			from.Items.Remove(item);
		}
		from.Items.Remove(it);
	}

	public static (int transmogs, int cosmetics) UnlockAllCosmetics(GameData gd, D3.Account.SavedDefinition acc)
	{
		D3.Account.SavedDefinition savedDefinition = acc;
		if (savedDefinition.AccountWideTransmogData == null)
		{
			BitPackedGbidArray bitPackedGbidArray = (savedDefinition.AccountWideTransmogData = new BitPackedGbidArray());
		}
		savedDefinition = acc;
		CosmeticItemSavedData cosmeticItemSavedData;
		if (savedDefinition.AccountWideCosmeticItemData == null)
		{
			cosmeticItemSavedData = (savedDefinition.AccountWideCosmeticItemData = new CosmeticItemSavedData());
		}
		HashSet<int> hashSet = acc.AccountWideCosmeticItemData.CosmeticItems?.Elements.ToHashSet() ?? new HashSet<int>();
		cosmeticItemSavedData = acc.AccountWideCosmeticItemData;
		if (cosmeticItemSavedData.CosmeticItems == null)
		{
			BitPackedGbidArray bitPackedGbidArray = (cosmeticItemSavedData.CosmeticItems = new BitPackedGbidArray());
		}
		int num = 0;
		foreach (ItemDef item in gd.Items.Where((ItemDef d) => d.Type != null && (d.Type.IsA("CosmeticWings") || d.Type.IsA("CosmeticPet") || d.Type.IsA("CosmeticPennant") || d.Type.IsA("CosmeticPortraitFrame"))))
		{
			if (hashSet.Add(item.Gbid))
			{
				acc.AccountWideCosmeticItemData.CosmeticItems.Elements.Add(item.Gbid);
				num++;
			}
		}
		return (transmogs: 0, cosmetics: num);
	}
}
