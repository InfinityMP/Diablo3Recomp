namespace D3Core;

public sealed record FoundSave(string Label, string Folder, SaveKind Kind)
{
	public override string ToString()
	{
		return Label;
	}
}
