using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace D3Core;

public sealed class ItemTypeDef
{
	public int Gbid { get; set; }

	public string Name { get; set; }

	public int ParentGbid { get; set; }

	public uint ClassMask { get; set; }

	public int[] Slots { get; set; }

	[JsonIgnore]
	public ItemTypeDef Parent { get; set; }

	public bool IsA(string typeName)
	{
		for (ItemTypeDef itemTypeDef = this; itemTypeDef != null; itemTypeDef = itemTypeDef.Parent)
		{
			if (string.Equals(itemTypeDef.Name, typeName, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> EffectiveSlots()
	{
		for (ItemTypeDef itemTypeDef = this; itemTypeDef != null; itemTypeDef = itemTypeDef.Parent)
		{
			if (itemTypeDef.Slots != null && itemTypeDef.Slots.Any((int s) => s > 0))
			{
				return itemTypeDef.Slots.Where((int s) => s > 0);
			}
		}
		return Array.Empty<int>();
	}

	public uint EffectiveClassMask()
	{
		for (ItemTypeDef itemTypeDef = this; itemTypeDef != null; itemTypeDef = itemTypeDef.Parent)
		{
			if (itemTypeDef.ClassMask != 0)
			{
				return itemTypeDef.ClassMask;
			}
		}
		return 0u;
	}
}
