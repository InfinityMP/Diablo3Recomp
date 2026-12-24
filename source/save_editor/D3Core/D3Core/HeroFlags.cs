using D3.Hero;

namespace D3Core;

public static class HeroFlags
{
	public const uint Female = 2u;

	public const uint HardcoreBit = 4u;

	public static bool IsFemale(Digest d)
	{
		return (d.PlayerFlags & 2) != 0;
	}

	public static bool Hardcore(Digest d)
	{
		return (d.PlayerFlags & 4) != 0;
	}

	public static bool Seasonal(Digest d)
	{
		return d.SeasonCreated != 0;
	}
}
