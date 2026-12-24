using System.Text.Json.Serialization;

namespace D3Core;

public sealed class ItemDef
{
	public int Gbid { get; set; }

	public string Name { get; set; }

	public string Display { get; set; }

	public int TypeGbid { get; set; }

	public int ActorSno { get; set; }

	public string Source { get; set; }

	public int Quality { get; set; }

	public string SetName { get; set; }

	public uint[] Icons { get; set; }

	[JsonIgnore]
	public ItemTypeDef Type { get; set; }

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(Display))
		{
			return Display + "  (" + Name + ")";
		}
		return Name;
	}
}
