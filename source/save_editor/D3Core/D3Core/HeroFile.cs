using System.IO;
using D3.Hero;

namespace D3Core;

public sealed class HeroFile
{
	public string Path { get; init; }

	public SavedDefinition Data { get; set; }

	public byte[] Original { get; init; }

	public bool Deleted { get; set; }

	public string Name => Data?.Digest?.HeroName ?? System.IO.Path.GetFileNameWithoutExtension(Path);

	public override string ToString()
	{
		Digest digest = Data?.Digest;
		if (digest == null)
		{
			return Name;
		}
		string value = (HeroFlags.Seasonal(digest) ? " · Seasonal" : "");
		string value2 = (HeroFlags.Hardcore(digest) ? " · HC" : "");
		return $"{digest.HeroName}  ·  {HeroClasses.Name(digest.GbidClass)} {digest.Level}{value}{value2}";
	}
}
