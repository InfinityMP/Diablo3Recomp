using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace D3Core;

public sealed class GameData
{
	public const int CacheVersion = 6;

	private static readonly Dictionary<string, string> AffixWords = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["Str"] = "Strength",
		["Dex"] = "Dexterity",
		["Int"] = "Intelligence",
		["Vit"] = "Vitality",
		["AllStats"] = "All Stats",
		["CriticalChance"] = "Critical Hit Chance",
		["CriticalDamage"] = "Critical Hit Damage",
		["Haste"] = "Attack Speed",
		["HitLife"] = "Life per Hit",
		["Regen"] = "Life Regeneration",
		["Run"] = "Movement Speed",
		["ResistAll"] = "All Resistance",
		["Experience"] = "Experience",
		["Sockets"] = "Sockets",
		["Thorns"] = "Thorns",
		["HealthGlobeBonus"] = "Health Globe Healing",
		["GoldPickUpRadius"] = "Pickup Radius",
		["Damage"] = "Damage",
		["DamageBonusPhysical"] = "Physical Damage",
		["LifeSteal"] = "Life Steal",
		["Armor"] = "Armor",
		["PhysicalResist"] = "Physical Resistance",
		["FireResist"] = "Fire Resistance",
		["ColdResist"] = "Cold Resistance",
		["LightningResist"] = "Lightning Resistance",
		["PoisonResist"] = "Poison Resistance",
		["ArcaneResist"] = "Arcane Resistance",
		["REQ"] = "Reduced Level Requirement",
		["Durability"] = "Durability",
		["Indestructible"] = "Ignores Durability Loss",
		["CooldownReduction"] = "Cooldown Reduction",
		["ResourceCostReduction"] = "Resource Cost Reduction",
		["AreaDamage"] = "Area Damage",
		["Life"] = "Life",
		["EliteDamage"] = "Damage vs Elites",
		["EliteDamageReduction"] = "Reduced Damage from Elites",
		["MeleeDamageReduction"] = "Reduced Melee Damage",
		["RangedDamageReduction"] = "Reduced Ranged Damage",
		["GoldFind"] = "Gold Find",
		["MagicFind"] = "Magic Find",
		["BlockChance"] = "Block Chance",
		["LifeOnKill"] = "Life per Kill",
		["Skill"] = "Skill Damage"
	};

	public int Version { get; set; } = 6;

	public string Language { get; set; } = "enUS";

	public List<ItemDef> Items { get; set; } = new List<ItemDef>();

	public List<ItemTypeDef> Types { get; set; } = new List<ItemTypeDef>();

	public List<AffixDef> Affixes { get; set; } = new List<AffixDef>();

	public List<string> Atlases { get; set; } = new List<string>();

	public List<FrameRef> Frames { get; set; } = new List<FrameRef>();

	[JsonIgnore]
	public Dictionary<uint, FrameRef> FrameByHash { get; private set; } = new Dictionary<uint, FrameRef>();

	public bool HasArt => Frames.Count > 0;

	[JsonIgnore]
	public Dictionary<int, ItemDef> ItemByGbid { get; private set; } = new Dictionary<int, ItemDef>();

	[JsonIgnore]
	public Dictionary<int, ItemTypeDef> TypeByGbid { get; private set; } = new Dictionary<int, ItemTypeDef>();

	[JsonIgnore]
	public Dictionary<int, AffixDef> AffixByGbid { get; private set; } = new Dictionary<int, AffixDef>();

	public static uint Hash(string s, bool lower = true)
	{
		uint num = 0u;
		byte[] bytes = Encoding.ASCII.GetBytes(lower ? s.ToLowerInvariant() : s);
		foreach (byte b in bytes)
		{
			num = num * 33 + b;
		}
		return num;
	}

	public static int Gbid(string s)
	{
		return (int)Hash(s);
	}

	public void Index()
	{
		FrameByHash = new Dictionary<uint, FrameRef>();
		foreach (FrameRef frame in Frames)
		{
			FrameByHash.TryAdd(frame.Hash, frame);
		}
		TypeByGbid = (from t in Types
			group t by t.Gbid).ToDictionary((IGrouping<int, ItemTypeDef> g) => g.Key, (IGrouping<int, ItemTypeDef> g) => g.First());
		foreach (ItemTypeDef type in Types)
		{
			type.Parent = TypeByGbid.GetValueOrDefault(type.ParentGbid);
		}
		ItemByGbid = (from i in Items
			group i by i.Gbid).ToDictionary((IGrouping<int, ItemDef> g) => g.Key, (IGrouping<int, ItemDef> g) => g.First());
		foreach (ItemDef item in Items)
		{
			item.Type = TypeByGbid.GetValueOrDefault(item.TypeGbid);
		}
		AffixByGbid = (from a in Affixes
			group a by a.Gbid).ToDictionary((IGrouping<int, AffixDef> g) => g.Key, (IGrouping<int, AffixDef> g) => g.First());
	}

	public string ItemName(int gbid)
	{
		if (gbid != -1 && gbid != 0)
		{
			if (!ItemByGbid.TryGetValue(gbid, out var value))
			{
				return $"GBID {gbid}";
			}
			if (!string.IsNullOrEmpty(value.Display))
			{
				return value.Display;
			}
			return value.Name;
		}
		return "";
	}

	public string AffixName(int gbid)
	{
		if (!AffixByGbid.TryGetValue(gbid, out var value))
		{
			return $"Affix {gbid}";
		}
		return value.Display;
	}

	public static string CStr(byte[] d, int off, int len)
	{
		if (off < 0 || len <= 0 || off + len > d.Length)
		{
			return "";
		}
		int num = len;
		while (num > 0 && d[off + num - 1] == 0)
		{
			num--;
		}
		return Encoding.UTF8.GetString(d, off, num);
	}

	private static int I32(byte[] d, int o)
	{
		return BitConverter.ToInt32(d, o);
	}

	private static uint U32(byte[] d, int o)
	{
		return BitConverter.ToUInt32(d, o);
	}

	public static (int start, int size) Table(byte[] d)
	{
		for (int i = 0; i < 60; i += 2)
		{
			int num = 16 + i * 4;
			if (num + 8 > d.Length)
			{
				break;
			}
			uint num2 = U32(d, num);
			uint num3 = U32(d, num + 4);
			if (i >= 6 && num2 == 568 && num3 != 0)
			{
				return (start: (int)(16 + num2), size: (int)num3);
			}
		}
		return (start: 0, size: 0);
	}

	public static Dictionary<uint, string> LoadStringList(byte[] d)
	{
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		if (d == null || d.Length < 64)
		{
			return dictionary;
		}
		for (int i = 56; i + 24 <= d.Length; i += 24)
		{
			uint num = U32(d, i + 8);
			uint num2 = U32(d, i + 12);
			uint num3 = U32(d, i + 16);
			if ((num == 0 && num2 == 0 && num3 == 0) || 16 + num + num2 > d.Length)
			{
				break;
			}
			dictionary[num3] = CStr(d, (int)(16 + num), (int)num2);
		}
		return dictionary;
	}

	public static GameData Build(IGameFiles files, string lang = "enUS", Action<string> progress = null)
	{
		GameData gameData = new GameData
		{
			Language = lang
		};
		progress?.Invoke("Reading item names");
		Dictionary<uint, string> dictionary = LoadStringList(files.Read("StringList\\Items.stl|" + lang) ?? files.Read("StringList\\Items.stl|enUS"));
		LoadStringList(files.Read("StringList\\ItemSets.stl|" + lang));
		progress?.Invoke("Reading item types");
		byte[] array = files.Read("GameBalance\\ItemTypes.gam");
		if (array != null)
		{
			(int start, int size) tuple = Table(array);
			int item = tuple.start;
			int item2 = tuple.size;
			for (int i = item; i + 96 <= item + item2; i += 96)
			{
				string text = CStr(array, 16 + I32(array, i), I32(array, i + 4));
				gameData.Types.Add(new ItemTypeDef
				{
					Gbid = Gbid(text),
					Name = text,
					ParentGbid = I32(array, i + 24),
					ClassMask = U32(array, i + 40),
					Slots = new int[4]
					{
						I32(array, i + 44),
						I32(array, i + 48),
						I32(array, i + 52),
						I32(array, i + 56)
					}
				});
			}
		}
		progress?.Invoke("Reading items");
		foreach (string item5 in files.Names.Where((string n) => n.StartsWith("GameBalance\\Items_", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".gam", StringComparison.OrdinalIgnoreCase)).ToList())
		{
			byte[] array2 = files.Read(item5);
			if (array2 == null)
			{
				continue;
			}
			var (num, num2) = Table(array2);
			if (num == 0 || num2 % 800 != 0)
			{
				continue;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item5.Replace('\\', '/'));
			bool flag = fileNameWithoutExtension.Contains("Legendary", StringComparison.OrdinalIgnoreCase);
			for (int num3 = num; num3 + 800 <= num + num2; num3 += 800)
			{
				string text2 = CStr(array2, 16 + I32(array2, num3), I32(array2, num3 + 4));
				if (text2.Length != 0)
				{
					dictionary.TryGetValue(Hash(text2, lower: false), out var value);
					gameData.Items.Add(new ItemDef
					{
						Gbid = Gbid(text2),
						Name = text2,
						Display = (value ?? ""),
						ActorSno = I32(array2, num3 + 24),
						TypeGbid = I32(array2, num3 + 28),
						Source = fileNameWithoutExtension,
						Quality = (flag ? 9 : 0)
					});
				}
			}
		}
		progress?.Invoke("Reading affixes");
		LoadStringList(files.Read("StringList\\Affixes.stl|" + lang));
		string[] array3 = new string[1] { "GameBalance\\1xx_AffixList.gam" };
		foreach (string name in array3)
		{
			byte[] array4 = files.Read(name);
			if (array4 == null)
			{
				continue;
			}
			var (num5, num6) = Table(array4);
			if (num5 == 0)
			{
				continue;
			}
			for (int num7 = num5; num7 + 544 <= num5 + num6; num7 += 544)
			{
				string text3 = CStr(array4, 16 + I32(array4, num7), I32(array4, num7 + 4));
				if (text3.Length != 0)
				{
					(float, float) tuple4 = FormulaRange(array4, num7);
					float item3 = tuple4.Item1;
					float item4 = tuple4.Item2;
					AffixDef affixDef = MakeAffix(text3, item3, item4);
					affixDef.MaxLevel = I32(array4, num7 + 80);
					gameData.Affixes.Add(affixDef);
				}
			}
		}
		try
		{
			ReadArt(gameData, files, progress);
		}
		catch
		{
			gameData.Frames.Clear();
			gameData.Atlases.Clear();
		}
		gameData.Index();
		return gameData;
	}

	private static void ReadArt(GameData gd, IGameFiles files, Action<string> progress)
	{
		List<string> list = files.Names.ToList();
		List<string> list2 = list.Where((string n) => n.StartsWith("Textures\\2DInventory", StringComparison.OrdinalIgnoreCase) || n.StartsWith("Textures\\2DUIInventoryClasses", StringComparison.OrdinalIgnoreCase) || n.Equals("Textures\\2DUI_Elixirs.tex", StringComparison.OrdinalIgnoreCase) || n.Equals("Textures\\2DUITieredRifts1.tex", StringComparison.OrdinalIgnoreCase)).ToList();
		if (list2.Count == 0)
		{
			return;
		}
		progress?.Invoke("Reading item pictures");
		HashSet<int> hashSet = new HashSet<int>(gd.Items.Select((ItemDef i) => i.ActorSno));
		Dictionary<int, uint[]> dictionary = new Dictionary<int, uint[]>();
		foreach (string item in list)
		{
			if (!item.StartsWith("Actor\\", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			byte[] array = files.Read(item);
			if (array == null || array.Length < 432)
			{
				continue;
			}
			int num = I32(array, 16);
			if (hashSet.Contains(num))
			{
				uint[] array2 = new uint[16];
				for (int num2 = 0; num2 < 16; num2++)
				{
					array2[num2] = U32(array, 368 + 4 * num2);
				}
				dictionary[num] = array2;
			}
		}
		foreach (ItemDef item2 in gd.Items)
		{
			if (dictionary.TryGetValue(item2.ActorSno, out var value))
			{
				item2.Icons = value;
			}
		}
		foreach (string item3 in list2)
		{
			List<TexFrame> list3 = Tex.Frames(files.Read(item3));
			if (list3.Count == 0)
			{
				continue;
			}
			int count = gd.Atlases.Count;
			gd.Atlases.Add(item3);
			foreach (TexFrame item4 in list3)
			{
				if (item4.Hash != 0)
				{
					gd.Frames.Add(new FrameRef
					{
						Hash = item4.Hash,
						Atlas = count,
						U0 = item4.U0,
						V0 = item4.V0,
						U1 = item4.U1,
						V1 = item4.V1
					});
				}
			}
		}
	}

	private static (float, float) FormulaRange(byte[] d, int r)
	{
		try
		{
			int num = I32(d, r + 384);
			int num2 = I32(d, r + 388);
			if (num <= 0 || num2 <= 0)
			{
				return (0f, 0f);
			}
			int num3 = 16 + num;
			int num4 = num3 + num2;
			Stack<float> stack = new Stack<float>();
			float num5 = 0f;
			float num6 = 0f;
			bool flag = false;
			while (num3 + 4 <= num4 && num3 + 4 <= d.Length)
			{
				int num7 = I32(d, num3);
				num3 += 4;
				switch (num7)
				{
				case 6:
					stack.Push(BitConverter.ToSingle(d, num3));
					num3 += 4;
					continue;
				case 1:
					num3 += 4;
					if (stack.Count >= 2)
					{
						num6 = stack.Pop();
						num5 = stack.Pop();
						flag = true;
					}
					continue;
				default:
					if (((num7 == 14) & flag) && stack.Count > 0)
					{
						float num8 = stack.Pop();
						if (num8 != 0f)
						{
							num5 /= num8;
							num6 /= num8;
						}
					}
					else
					{
						_ = 14;
					}
					continue;
				case 0:
					break;
				}
				break;
			}
			if (flag)
			{
				return (num5, num6);
			}
			if (stack.Count == 1)
			{
				float num9 = stack.Pop();
				return (num9, num9);
			}
			return (0f, 0f);
		}
		catch
		{
			return (0f, 0f);
		}
	}

	private static AffixDef MakeAffix(string name, float mn, float mx)
	{
		string text;
		if (!name.StartsWith("1xx_", StringComparison.OrdinalIgnoreCase))
		{
			text = name;
		}
		else
		{
			text = name.Substring(4, name.Length - 4);
		}
		string text2 = text;
		string[] array = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		string text3 = ((array.Length != 0) ? array[0] : text2);
		string text4;
		if (text3.StartsWith("Skill_", StringComparison.OrdinalIgnoreCase))
		{
			string[] array2 = text3.Split('_');
			text4 = ((array2.Length >= 3) ? (SplitCamel(array2[2]) + " damage (" + array2[1] + ")") : text3);
		}
		else
		{
			text4 = (AffixWords.TryGetValue(text3, out var value) ? value : SplitCamel(text3));
		}
		string text5 = string.Join(' ', array.Skip(1));
		string text6 = ((mn != 0f || mx != 0f) ? $"  [{Fmt(mn)}-{Fmt(mx)}]" : "");
		return new AffixDef
		{
			Gbid = Gbid(name),
			Name = name,
			Group = text3,
			Display = ((text5.Length > 0) ? (text4 + " " + text5) : text4) + text6,
			Min = mn,
			Max = mx
		};
	}

	private static string Fmt(float f)
	{
		if (!(Math.Abs(f) < 1f) || f == 0f)
		{
			return f.ToString("0.##");
		}
		return f.ToString("0.###");
	}

	private static string SplitCamel(string s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < s.Length; i++)
		{
			if (i > 0 && char.IsUpper(s[i]) && char.IsLower(s[i - 1]))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(s[i]);
		}
		return stringBuilder.ToString();
	}

	public void SaveCache(string path)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		File.WriteAllText(path, JsonSerializer.Serialize(this));
	}

	public static GameData LoadCache(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			GameData gameData = JsonSerializer.Deserialize<GameData>(File.ReadAllText(path));
			if (gameData == null || gameData.Version != 6 || gameData.Items.Count == 0)
			{
				return null;
			}
			gameData.Index();
			return gameData;
		}
		catch
		{
			return null;
		}
	}

	public static GameData FromD3sfLists(string gbidList, string affixList)
	{
		GameData gameData = new GameData();
		if (File.Exists(gbidList))
		{
			foreach (string item in File.ReadLines(gbidList))
			{
				string[] array = item.Split('\t');
				if (array.Length >= 3 && int.TryParse(array[0].Trim(), out var result) && result != 0 && result != -1)
				{
					string text = ((array.Length > 2) ? array[2].Trim() : "");
					string source = ((array.Length > 4) ? array[4].Trim() : "");
					gameData.Items.Add(new ItemDef
					{
						Gbid = result,
						Name = text,
						Display = text,
						Source = source
					});
				}
			}
		}
		if (File.Exists(affixList))
		{
			foreach (string item2 in File.ReadLines(affixList))
			{
				string[] array2 = item2.Split('\t');
				if (array2.Length >= 3 && int.TryParse(array2[0].Trim(), out var result2) && result2 != 0 && result2 != -1)
				{
					gameData.Affixes.Add(new AffixDef
					{
						Gbid = result2,
						Name = array2[2].Trim(),
						Display = array2[2].Trim()
					});
				}
			}
		}
		gameData.Index();
		return gameData;
	}
}
