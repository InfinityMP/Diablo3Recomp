namespace D3Core;

public sealed class AffixDef
{
	public int Gbid { get; set; }

	public string Name { get; set; }

	public string Display { get; set; }

	public string Group { get; set; }

	public float Min { get; set; }

	public float Max { get; set; }

	public int MaxLevel { get; set; }

	public override string ToString()
	{
		return Display;
	}
}
