using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AccountProfile : IMessage<AccountProfile>, IMessage, IEquatable<AccountProfile>, IDeepCloneable<AccountProfile>, IBufferMessage
{
	private static readonly MessageParser<AccountProfile> _parser = new MessageParser<AccountProfile>(() => new AccountProfile());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DeprecatedHighestDifficultyFieldNumber = 1;

	private static readonly uint DeprecatedHighestDifficultyDefaultValue = 0u;

	private uint deprecatedHighestDifficulty_;

	public const int HighestBossDifficulty1FieldNumber = 2;

	private static readonly uint HighestBossDifficulty1DefaultValue = 0u;

	private uint highestBossDifficulty1_;

	public const int HighestBossDifficulty2FieldNumber = 3;

	private static readonly uint HighestBossDifficulty2DefaultValue = 0u;

	private uint highestBossDifficulty2_;

	public const int HighestBossDifficulty3FieldNumber = 4;

	private static readonly uint HighestBossDifficulty3DefaultValue = 0u;

	private uint highestBossDifficulty3_;

	public const int HighestBossDifficulty4FieldNumber = 5;

	private static readonly uint HighestBossDifficulty4DefaultValue = 0u;

	private uint highestBossDifficulty4_;

	public const int MonstersKilledFieldNumber = 6;

	private static readonly ulong MonstersKilledDefaultValue = 0uL;

	private ulong monstersKilled_;

	public const int ElitesKilledFieldNumber = 7;

	private static readonly ulong ElitesKilledDefaultValue = 0uL;

	private ulong elitesKilled_;

	public const int GoldCollectedFieldNumber = 8;

	private static readonly ulong GoldCollectedDefaultValue = 0uL;

	private ulong goldCollected_;

	public const int HighestHardcoreLevelFieldNumber = 9;

	private static readonly ulong HighestHardcoreLevelDefaultValue = 0uL;

	private ulong highestHardcoreLevel_;

	public const int HardcoreMonstersKilledFieldNumber = 10;

	private static readonly ulong HardcoreMonstersKilledDefaultValue = 0uL;

	private ulong hardcoreMonstersKilled_;

	public const int ClassBarbarianFieldNumber = 11;

	private ClassInfo classBarbarian_;

	public const int ClassDemonhunterFieldNumber = 12;

	private ClassInfo classDemonhunter_;

	public const int ClassMonkFieldNumber = 13;

	private ClassInfo classMonk_;

	public const int ClassWitchdoctorFieldNumber = 14;

	private ClassInfo classWitchdoctor_;

	public const int ClassWizardFieldNumber = 15;

	private ClassInfo classWizard_;

	public const int ClassCrusaderFieldNumber = 16;

	private ClassInfo classCrusader_;

	public const int ClassNecromancerFieldNumber = 17;

	private ClassInfo classNecromancer_;

	public const int PvpWinsFieldNumber = 18;

	private static readonly uint PvpWinsDefaultValue = 0u;

	private uint pvpWins_;

	public const int PvpTakedownsFieldNumber = 19;

	private static readonly uint PvpTakedownsDefaultValue = 0u;

	private uint pvpTakedowns_;

	public const int PvpDamageFieldNumber = 20;

	private static readonly ulong PvpDamageDefaultValue = 0uL;

	private ulong pvpDamage_;

	public const int SeasonIdFieldNumber = 21;

	private static readonly uint SeasonIdDefaultValue = 0u;

	private uint seasonId_;

	public const int HighestBossDifficulty5FieldNumber = 22;

	private static readonly uint HighestBossDifficulty5DefaultValue = 0u;

	private uint highestBossDifficulty5_;

	public const int DeprecatedBestLadderParagonLevelFieldNumber = 23;

	private static readonly uint DeprecatedBestLadderParagonLevelDefaultValue = 0u;

	private uint deprecatedBestLadderParagonLevel_;

	public const int ParagonLevelFieldNumber = 24;

	private static readonly uint ParagonLevelDefaultValue = 0u;

	private uint paragonLevel_;

	public const int ParagonXpNextFieldNumber = 25;

	private static readonly ulong ParagonXpNextDefaultValue = 0uL;

	private ulong paragonXpNext_;

	public const int SeasonsFieldNumber = 26;

	private static readonly FieldCodec<uint> _repeated_seasons_codec = FieldCodec.ForUInt32(208u);

	private readonly RepeatedField<uint> seasons_ = new RepeatedField<uint>();

	public const int ParagonLevelHardcoreFieldNumber = 27;

	private static readonly uint ParagonLevelHardcoreDefaultValue = 0u;

	private uint paragonLevelHardcore_;

	public const int ParagonXpNextHardcoreFieldNumber = 28;

	private static readonly ulong ParagonXpNextHardcoreDefaultValue = 0uL;

	private ulong paragonXpNextHardcore_;

	public const int BountiesCompletedFieldNumber = 29;

	private static readonly uint BountiesCompletedDefaultValue = 0u;

	private uint bountiesCompleted_;

	public const int LootRunsCompletedFieldNumber = 30;

	private static readonly uint LootRunsCompletedDefaultValue = 0u;

	private uint lootRunsCompleted_;

	public const int HighestLevelFieldNumber = 31;

	private static readonly ulong HighestLevelDefaultValue = 0uL;

	private ulong highestLevel_;

	public const int BloodShardsCollectedFieldNumber = 32;

	private static readonly ulong BloodShardsCollectedDefaultValue = 0uL;

	private ulong bloodShardsCollected_;

	public const int HeroesFieldNumber = 34;

	private static readonly FieldCodec<HeroMiniProfile> _repeated_heroes_codec = FieldCodec.ForMessage(274u, HeroMiniProfile.Parser);

	private readonly RepeatedField<HeroMiniProfile> heroes_ = new RepeatedField<HeroMiniProfile>();

	public const int LeaderboardErasWithScoresFieldNumber = 35;

	private static readonly FieldCodec<uint> _repeated_leaderboardErasWithScores_codec = FieldCodec.ForUInt32(280u);

	private readonly RepeatedField<uint> leaderboardErasWithScores_ = new RepeatedField<uint>();

	public const int NumFallenHeroesFieldNumber = 36;

	private static readonly uint NumFallenHeroesDefaultValue = 0u;

	private uint numFallenHeroes_;

	public const int SeasonJourneyRankFieldNumber = 37;

	private static readonly ulong SeasonJourneyRankDefaultValue = 0uL;

	private ulong seasonJourneyRank_;

	public const int DeletedHeroesFieldNumber = 38;

	private static readonly FieldCodec<uint> _repeated_deletedHeroes_codec = FieldCodec.ForUInt32(304u);

	private readonly RepeatedField<uint> deletedHeroes_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AccountProfile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[11];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedHighestDifficulty
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return deprecatedHighestDifficulty_;
			}
			return DeprecatedHighestDifficultyDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			deprecatedHighestDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedHighestDifficulty => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestBossDifficulty1
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return highestBossDifficulty1_;
			}
			return HighestBossDifficulty1DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			highestBossDifficulty1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestBossDifficulty1 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestBossDifficulty2
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return highestBossDifficulty2_;
			}
			return HighestBossDifficulty2DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			highestBossDifficulty2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestBossDifficulty2 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestBossDifficulty3
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return highestBossDifficulty3_;
			}
			return HighestBossDifficulty3DefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			highestBossDifficulty3_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestBossDifficulty3 => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestBossDifficulty4
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return highestBossDifficulty4_;
			}
			return HighestBossDifficulty4DefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			highestBossDifficulty4_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestBossDifficulty4 => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MonstersKilled
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return monstersKilled_;
			}
			return MonstersKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			monstersKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMonstersKilled => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ElitesKilled
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return elitesKilled_;
			}
			return ElitesKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			elitesKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasElitesKilled => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GoldCollected
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return goldCollected_;
			}
			return GoldCollectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			goldCollected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGoldCollected => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HighestHardcoreLevel
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return highestHardcoreLevel_;
			}
			return HighestHardcoreLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			highestHardcoreLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestHardcoreLevel => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HardcoreMonstersKilled
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return hardcoreMonstersKilled_;
			}
			return HardcoreMonstersKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			hardcoreMonstersKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHardcoreMonstersKilled => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassBarbarian
	{
		get
		{
			return classBarbarian_;
		}
		set
		{
			classBarbarian_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassDemonhunter
	{
		get
		{
			return classDemonhunter_;
		}
		set
		{
			classDemonhunter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassMonk
	{
		get
		{
			return classMonk_;
		}
		set
		{
			classMonk_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassWitchdoctor
	{
		get
		{
			return classWitchdoctor_;
		}
		set
		{
			classWitchdoctor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassWizard
	{
		get
		{
			return classWizard_;
		}
		set
		{
			classWizard_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassCrusader
	{
		get
		{
			return classCrusader_;
		}
		set
		{
			classCrusader_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo ClassNecromancer
	{
		get
		{
			return classNecromancer_;
		}
		set
		{
			classNecromancer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpWins
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return pvpWins_;
			}
			return PvpWinsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			pvpWins_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpWins => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpTakedowns
	{
		get
		{
			if ((_hasBits0 & 0x800) != 0)
			{
				return pvpTakedowns_;
			}
			return PvpTakedownsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			pvpTakedowns_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpTakedowns => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PvpDamage
	{
		get
		{
			if ((_hasBits0 & 0x1000) != 0)
			{
				return pvpDamage_;
			}
			return PvpDamageDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			pvpDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpDamage => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonId
	{
		get
		{
			if ((_hasBits0 & 0x2000) != 0)
			{
				return seasonId_;
			}
			return SeasonIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonId => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestBossDifficulty5
	{
		get
		{
			if ((_hasBits0 & 0x4000) != 0)
			{
				return highestBossDifficulty5_;
			}
			return HighestBossDifficulty5DefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			highestBossDifficulty5_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestBossDifficulty5 => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedBestLadderParagonLevel
	{
		get
		{
			if ((_hasBits0 & 0x8000) != 0)
			{
				return deprecatedBestLadderParagonLevel_;
			}
			return DeprecatedBestLadderParagonLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			deprecatedBestLadderParagonLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedBestLadderParagonLevel => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ParagonLevel
	{
		get
		{
			if ((_hasBits0 & 0x10000) != 0)
			{
				return paragonLevel_;
			}
			return ParagonLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			paragonLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasParagonLevel => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ParagonXpNext
	{
		get
		{
			if ((_hasBits0 & 0x20000) != 0)
			{
				return paragonXpNext_;
			}
			return ParagonXpNextDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			paragonXpNext_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasParagonXpNext => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> Seasons => seasons_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ParagonLevelHardcore
	{
		get
		{
			if ((_hasBits0 & 0x40000) != 0)
			{
				return paragonLevelHardcore_;
			}
			return ParagonLevelHardcoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			paragonLevelHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasParagonLevelHardcore => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ParagonXpNextHardcore
	{
		get
		{
			if ((_hasBits0 & 0x80000) != 0)
			{
				return paragonXpNextHardcore_;
			}
			return ParagonXpNextHardcoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			paragonXpNextHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasParagonXpNextHardcore => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BountiesCompleted
	{
		get
		{
			if ((_hasBits0 & 0x100000) != 0)
			{
				return bountiesCompleted_;
			}
			return BountiesCompletedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			bountiesCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBountiesCompleted => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LootRunsCompleted
	{
		get
		{
			if ((_hasBits0 & 0x200000) != 0)
			{
				return lootRunsCompleted_;
			}
			return LootRunsCompletedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			lootRunsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLootRunsCompleted => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HighestLevel
	{
		get
		{
			if ((_hasBits0 & 0x400000) != 0)
			{
				return highestLevel_;
			}
			return HighestLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			highestLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestLevel => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BloodShardsCollected
	{
		get
		{
			if ((_hasBits0 & 0x800000) != 0)
			{
				return bloodShardsCollected_;
			}
			return BloodShardsCollectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			bloodShardsCollected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBloodShardsCollected => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HeroMiniProfile> Heroes => heroes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LeaderboardErasWithScores => leaderboardErasWithScores_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NumFallenHeroes
	{
		get
		{
			if ((_hasBits0 & 0x1000000) != 0)
			{
				return numFallenHeroes_;
			}
			return NumFallenHeroesDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			numFallenHeroes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumFallenHeroes => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong SeasonJourneyRank
	{
		get
		{
			if ((_hasBits0 & 0x2000000) != 0)
			{
				return seasonJourneyRank_;
			}
			return SeasonJourneyRankDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			seasonJourneyRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonJourneyRank => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DeletedHeroes => deletedHeroes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountProfile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountProfile(AccountProfile other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		deprecatedHighestDifficulty_ = other.deprecatedHighestDifficulty_;
		highestBossDifficulty1_ = other.highestBossDifficulty1_;
		highestBossDifficulty2_ = other.highestBossDifficulty2_;
		highestBossDifficulty3_ = other.highestBossDifficulty3_;
		highestBossDifficulty4_ = other.highestBossDifficulty4_;
		monstersKilled_ = other.monstersKilled_;
		elitesKilled_ = other.elitesKilled_;
		goldCollected_ = other.goldCollected_;
		highestHardcoreLevel_ = other.highestHardcoreLevel_;
		hardcoreMonstersKilled_ = other.hardcoreMonstersKilled_;
		classBarbarian_ = ((other.classBarbarian_ != null) ? other.classBarbarian_.Clone() : null);
		classDemonhunter_ = ((other.classDemonhunter_ != null) ? other.classDemonhunter_.Clone() : null);
		classMonk_ = ((other.classMonk_ != null) ? other.classMonk_.Clone() : null);
		classWitchdoctor_ = ((other.classWitchdoctor_ != null) ? other.classWitchdoctor_.Clone() : null);
		classWizard_ = ((other.classWizard_ != null) ? other.classWizard_.Clone() : null);
		classCrusader_ = ((other.classCrusader_ != null) ? other.classCrusader_.Clone() : null);
		classNecromancer_ = ((other.classNecromancer_ != null) ? other.classNecromancer_.Clone() : null);
		pvpWins_ = other.pvpWins_;
		pvpTakedowns_ = other.pvpTakedowns_;
		pvpDamage_ = other.pvpDamage_;
		seasonId_ = other.seasonId_;
		highestBossDifficulty5_ = other.highestBossDifficulty5_;
		deprecatedBestLadderParagonLevel_ = other.deprecatedBestLadderParagonLevel_;
		paragonLevel_ = other.paragonLevel_;
		paragonXpNext_ = other.paragonXpNext_;
		seasons_ = other.seasons_.Clone();
		paragonLevelHardcore_ = other.paragonLevelHardcore_;
		paragonXpNextHardcore_ = other.paragonXpNextHardcore_;
		bountiesCompleted_ = other.bountiesCompleted_;
		lootRunsCompleted_ = other.lootRunsCompleted_;
		highestLevel_ = other.highestLevel_;
		bloodShardsCollected_ = other.bloodShardsCollected_;
		heroes_ = other.heroes_.Clone();
		leaderboardErasWithScores_ = other.leaderboardErasWithScores_.Clone();
		numFallenHeroes_ = other.numFallenHeroes_;
		seasonJourneyRank_ = other.seasonJourneyRank_;
		deletedHeroes_ = other.deletedHeroes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountProfile Clone()
	{
		return new AccountProfile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedHighestDifficulty()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestBossDifficulty1()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestBossDifficulty2()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestBossDifficulty3()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestBossDifficulty4()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMonstersKilled()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearElitesKilled()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGoldCollected()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestHardcoreLevel()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHardcoreMonstersKilled()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpWins()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpTakedowns()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpDamage()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonId()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestBossDifficulty5()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedBestLadderParagonLevel()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParagonLevel()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParagonXpNext()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParagonLevelHardcore()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParagonXpNextHardcore()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBountiesCompleted()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLootRunsCompleted()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestLevel()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBloodShardsCollected()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumFallenHeroes()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonJourneyRank()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AccountProfile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AccountProfile other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DeprecatedHighestDifficulty != other.DeprecatedHighestDifficulty)
		{
			return false;
		}
		if (HighestBossDifficulty1 != other.HighestBossDifficulty1)
		{
			return false;
		}
		if (HighestBossDifficulty2 != other.HighestBossDifficulty2)
		{
			return false;
		}
		if (HighestBossDifficulty3 != other.HighestBossDifficulty3)
		{
			return false;
		}
		if (HighestBossDifficulty4 != other.HighestBossDifficulty4)
		{
			return false;
		}
		if (MonstersKilled != other.MonstersKilled)
		{
			return false;
		}
		if (ElitesKilled != other.ElitesKilled)
		{
			return false;
		}
		if (GoldCollected != other.GoldCollected)
		{
			return false;
		}
		if (HighestHardcoreLevel != other.HighestHardcoreLevel)
		{
			return false;
		}
		if (HardcoreMonstersKilled != other.HardcoreMonstersKilled)
		{
			return false;
		}
		if (!object.Equals(ClassBarbarian, other.ClassBarbarian))
		{
			return false;
		}
		if (!object.Equals(ClassDemonhunter, other.ClassDemonhunter))
		{
			return false;
		}
		if (!object.Equals(ClassMonk, other.ClassMonk))
		{
			return false;
		}
		if (!object.Equals(ClassWitchdoctor, other.ClassWitchdoctor))
		{
			return false;
		}
		if (!object.Equals(ClassWizard, other.ClassWizard))
		{
			return false;
		}
		if (!object.Equals(ClassCrusader, other.ClassCrusader))
		{
			return false;
		}
		if (!object.Equals(ClassNecromancer, other.ClassNecromancer))
		{
			return false;
		}
		if (PvpWins != other.PvpWins)
		{
			return false;
		}
		if (PvpTakedowns != other.PvpTakedowns)
		{
			return false;
		}
		if (PvpDamage != other.PvpDamage)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (HighestBossDifficulty5 != other.HighestBossDifficulty5)
		{
			return false;
		}
		if (DeprecatedBestLadderParagonLevel != other.DeprecatedBestLadderParagonLevel)
		{
			return false;
		}
		if (ParagonLevel != other.ParagonLevel)
		{
			return false;
		}
		if (ParagonXpNext != other.ParagonXpNext)
		{
			return false;
		}
		if (!seasons_.Equals(other.seasons_))
		{
			return false;
		}
		if (ParagonLevelHardcore != other.ParagonLevelHardcore)
		{
			return false;
		}
		if (ParagonXpNextHardcore != other.ParagonXpNextHardcore)
		{
			return false;
		}
		if (BountiesCompleted != other.BountiesCompleted)
		{
			return false;
		}
		if (LootRunsCompleted != other.LootRunsCompleted)
		{
			return false;
		}
		if (HighestLevel != other.HighestLevel)
		{
			return false;
		}
		if (BloodShardsCollected != other.BloodShardsCollected)
		{
			return false;
		}
		if (!heroes_.Equals(other.heroes_))
		{
			return false;
		}
		if (!leaderboardErasWithScores_.Equals(other.leaderboardErasWithScores_))
		{
			return false;
		}
		if (NumFallenHeroes != other.NumFallenHeroes)
		{
			return false;
		}
		if (SeasonJourneyRank != other.SeasonJourneyRank)
		{
			return false;
		}
		if (!deletedHeroes_.Equals(other.deletedHeroes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HasDeprecatedHighestDifficulty)
		{
			num ^= DeprecatedHighestDifficulty.GetHashCode();
		}
		if (HasHighestBossDifficulty1)
		{
			num ^= HighestBossDifficulty1.GetHashCode();
		}
		if (HasHighestBossDifficulty2)
		{
			num ^= HighestBossDifficulty2.GetHashCode();
		}
		if (HasHighestBossDifficulty3)
		{
			num ^= HighestBossDifficulty3.GetHashCode();
		}
		if (HasHighestBossDifficulty4)
		{
			num ^= HighestBossDifficulty4.GetHashCode();
		}
		if (HasMonstersKilled)
		{
			num ^= MonstersKilled.GetHashCode();
		}
		if (HasElitesKilled)
		{
			num ^= ElitesKilled.GetHashCode();
		}
		if (HasGoldCollected)
		{
			num ^= GoldCollected.GetHashCode();
		}
		if (HasHighestHardcoreLevel)
		{
			num ^= HighestHardcoreLevel.GetHashCode();
		}
		if (HasHardcoreMonstersKilled)
		{
			num ^= HardcoreMonstersKilled.GetHashCode();
		}
		if (classBarbarian_ != null)
		{
			num ^= ClassBarbarian.GetHashCode();
		}
		if (classDemonhunter_ != null)
		{
			num ^= ClassDemonhunter.GetHashCode();
		}
		if (classMonk_ != null)
		{
			num ^= ClassMonk.GetHashCode();
		}
		if (classWitchdoctor_ != null)
		{
			num ^= ClassWitchdoctor.GetHashCode();
		}
		if (classWizard_ != null)
		{
			num ^= ClassWizard.GetHashCode();
		}
		if (classCrusader_ != null)
		{
			num ^= ClassCrusader.GetHashCode();
		}
		if (classNecromancer_ != null)
		{
			num ^= ClassNecromancer.GetHashCode();
		}
		if (HasPvpWins)
		{
			num ^= PvpWins.GetHashCode();
		}
		if (HasPvpTakedowns)
		{
			num ^= PvpTakedowns.GetHashCode();
		}
		if (HasPvpDamage)
		{
			num ^= PvpDamage.GetHashCode();
		}
		if (HasSeasonId)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (HasHighestBossDifficulty5)
		{
			num ^= HighestBossDifficulty5.GetHashCode();
		}
		if (HasDeprecatedBestLadderParagonLevel)
		{
			num ^= DeprecatedBestLadderParagonLevel.GetHashCode();
		}
		if (HasParagonLevel)
		{
			num ^= ParagonLevel.GetHashCode();
		}
		if (HasParagonXpNext)
		{
			num ^= ParagonXpNext.GetHashCode();
		}
		num ^= seasons_.GetHashCode();
		if (HasParagonLevelHardcore)
		{
			num ^= ParagonLevelHardcore.GetHashCode();
		}
		if (HasParagonXpNextHardcore)
		{
			num ^= ParagonXpNextHardcore.GetHashCode();
		}
		if (HasBountiesCompleted)
		{
			num ^= BountiesCompleted.GetHashCode();
		}
		if (HasLootRunsCompleted)
		{
			num ^= LootRunsCompleted.GetHashCode();
		}
		if (HasHighestLevel)
		{
			num ^= HighestLevel.GetHashCode();
		}
		if (HasBloodShardsCollected)
		{
			num ^= BloodShardsCollected.GetHashCode();
		}
		num ^= heroes_.GetHashCode();
		num ^= leaderboardErasWithScores_.GetHashCode();
		if (HasNumFallenHeroes)
		{
			num ^= NumFallenHeroes.GetHashCode();
		}
		if (HasSeasonJourneyRank)
		{
			num ^= SeasonJourneyRank.GetHashCode();
		}
		num ^= deletedHeroes_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasDeprecatedHighestDifficulty)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(DeprecatedHighestDifficulty);
		}
		if (HasHighestBossDifficulty1)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(HighestBossDifficulty1);
		}
		if (HasHighestBossDifficulty2)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(HighestBossDifficulty2);
		}
		if (HasHighestBossDifficulty3)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(HighestBossDifficulty3);
		}
		if (HasHighestBossDifficulty4)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(HighestBossDifficulty4);
		}
		if (HasMonstersKilled)
		{
			output.WriteRawTag(48);
			output.WriteUInt64(MonstersKilled);
		}
		if (HasElitesKilled)
		{
			output.WriteRawTag(56);
			output.WriteUInt64(ElitesKilled);
		}
		if (HasGoldCollected)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(GoldCollected);
		}
		if (HasHighestHardcoreLevel)
		{
			output.WriteRawTag(72);
			output.WriteUInt64(HighestHardcoreLevel);
		}
		if (HasHardcoreMonstersKilled)
		{
			output.WriteRawTag(80);
			output.WriteUInt64(HardcoreMonstersKilled);
		}
		if (classBarbarian_ != null)
		{
			output.WriteRawTag(90);
			output.WriteMessage(ClassBarbarian);
		}
		if (classDemonhunter_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(ClassDemonhunter);
		}
		if (classMonk_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(ClassMonk);
		}
		if (classWitchdoctor_ != null)
		{
			output.WriteRawTag(114);
			output.WriteMessage(ClassWitchdoctor);
		}
		if (classWizard_ != null)
		{
			output.WriteRawTag(122);
			output.WriteMessage(ClassWizard);
		}
		if (classCrusader_ != null)
		{
			output.WriteRawTag(130, 1);
			output.WriteMessage(ClassCrusader);
		}
		if (classNecromancer_ != null)
		{
			output.WriteRawTag(138, 1);
			output.WriteMessage(ClassNecromancer);
		}
		if (HasPvpWins)
		{
			output.WriteRawTag(144, 1);
			output.WriteUInt32(PvpWins);
		}
		if (HasPvpTakedowns)
		{
			output.WriteRawTag(152, 1);
			output.WriteUInt32(PvpTakedowns);
		}
		if (HasPvpDamage)
		{
			output.WriteRawTag(160, 1);
			output.WriteUInt64(PvpDamage);
		}
		if (HasSeasonId)
		{
			output.WriteRawTag(168, 1);
			output.WriteUInt32(SeasonId);
		}
		if (HasHighestBossDifficulty5)
		{
			output.WriteRawTag(176, 1);
			output.WriteUInt32(HighestBossDifficulty5);
		}
		if (HasDeprecatedBestLadderParagonLevel)
		{
			output.WriteRawTag(184, 1);
			output.WriteUInt32(DeprecatedBestLadderParagonLevel);
		}
		if (HasParagonLevel)
		{
			output.WriteRawTag(192, 1);
			output.WriteUInt32(ParagonLevel);
		}
		if (HasParagonXpNext)
		{
			output.WriteRawTag(200, 1);
			output.WriteUInt64(ParagonXpNext);
		}
		seasons_.WriteTo(ref output, _repeated_seasons_codec);
		if (HasParagonLevelHardcore)
		{
			output.WriteRawTag(216, 1);
			output.WriteUInt32(ParagonLevelHardcore);
		}
		if (HasParagonXpNextHardcore)
		{
			output.WriteRawTag(224, 1);
			output.WriteUInt64(ParagonXpNextHardcore);
		}
		if (HasBountiesCompleted)
		{
			output.WriteRawTag(232, 1);
			output.WriteUInt32(BountiesCompleted);
		}
		if (HasLootRunsCompleted)
		{
			output.WriteRawTag(240, 1);
			output.WriteUInt32(LootRunsCompleted);
		}
		if (HasHighestLevel)
		{
			output.WriteRawTag(248, 1);
			output.WriteUInt64(HighestLevel);
		}
		if (HasBloodShardsCollected)
		{
			output.WriteRawTag(128, 2);
			output.WriteUInt64(BloodShardsCollected);
		}
		heroes_.WriteTo(ref output, _repeated_heroes_codec);
		leaderboardErasWithScores_.WriteTo(ref output, _repeated_leaderboardErasWithScores_codec);
		if (HasNumFallenHeroes)
		{
			output.WriteRawTag(160, 2);
			output.WriteUInt32(NumFallenHeroes);
		}
		if (HasSeasonJourneyRank)
		{
			output.WriteRawTag(168, 2);
			output.WriteUInt64(SeasonJourneyRank);
		}
		deletedHeroes_.WriteTo(ref output, _repeated_deletedHeroes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasDeprecatedHighestDifficulty)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedHighestDifficulty);
		}
		if (HasHighestBossDifficulty1)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestBossDifficulty1);
		}
		if (HasHighestBossDifficulty2)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestBossDifficulty2);
		}
		if (HasHighestBossDifficulty3)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestBossDifficulty3);
		}
		if (HasHighestBossDifficulty4)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestBossDifficulty4);
		}
		if (HasMonstersKilled)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MonstersKilled);
		}
		if (HasElitesKilled)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ElitesKilled);
		}
		if (HasGoldCollected)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GoldCollected);
		}
		if (HasHighestHardcoreLevel)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HighestHardcoreLevel);
		}
		if (HasHardcoreMonstersKilled)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HardcoreMonstersKilled);
		}
		if (classBarbarian_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClassBarbarian);
		}
		if (classDemonhunter_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClassDemonhunter);
		}
		if (classMonk_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClassMonk);
		}
		if (classWitchdoctor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClassWitchdoctor);
		}
		if (classWizard_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClassWizard);
		}
		if (classCrusader_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ClassCrusader);
		}
		if (classNecromancer_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ClassNecromancer);
		}
		if (HasPvpWins)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PvpWins);
		}
		if (HasPvpTakedowns)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PvpTakedowns);
		}
		if (HasPvpDamage)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(PvpDamage);
		}
		if (HasSeasonId)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(SeasonId);
		}
		if (HasHighestBossDifficulty5)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HighestBossDifficulty5);
		}
		if (HasDeprecatedBestLadderParagonLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DeprecatedBestLadderParagonLevel);
		}
		if (HasParagonLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ParagonLevel);
		}
		if (HasParagonXpNext)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(ParagonXpNext);
		}
		num += seasons_.CalculateSize(_repeated_seasons_codec);
		if (HasParagonLevelHardcore)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ParagonLevelHardcore);
		}
		if (HasParagonXpNextHardcore)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(ParagonXpNextHardcore);
		}
		if (HasBountiesCompleted)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BountiesCompleted);
		}
		if (HasLootRunsCompleted)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LootRunsCompleted);
		}
		if (HasHighestLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(HighestLevel);
		}
		if (HasBloodShardsCollected)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(BloodShardsCollected);
		}
		num += heroes_.CalculateSize(_repeated_heroes_codec);
		num += leaderboardErasWithScores_.CalculateSize(_repeated_leaderboardErasWithScores_codec);
		if (HasNumFallenHeroes)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NumFallenHeroes);
		}
		if (HasSeasonJourneyRank)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(SeasonJourneyRank);
		}
		num += deletedHeroes_.CalculateSize(_repeated_deletedHeroes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AccountProfile other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasDeprecatedHighestDifficulty)
		{
			DeprecatedHighestDifficulty = other.DeprecatedHighestDifficulty;
		}
		if (other.HasHighestBossDifficulty1)
		{
			HighestBossDifficulty1 = other.HighestBossDifficulty1;
		}
		if (other.HasHighestBossDifficulty2)
		{
			HighestBossDifficulty2 = other.HighestBossDifficulty2;
		}
		if (other.HasHighestBossDifficulty3)
		{
			HighestBossDifficulty3 = other.HighestBossDifficulty3;
		}
		if (other.HasHighestBossDifficulty4)
		{
			HighestBossDifficulty4 = other.HighestBossDifficulty4;
		}
		if (other.HasMonstersKilled)
		{
			MonstersKilled = other.MonstersKilled;
		}
		if (other.HasElitesKilled)
		{
			ElitesKilled = other.ElitesKilled;
		}
		if (other.HasGoldCollected)
		{
			GoldCollected = other.GoldCollected;
		}
		if (other.HasHighestHardcoreLevel)
		{
			HighestHardcoreLevel = other.HighestHardcoreLevel;
		}
		if (other.HasHardcoreMonstersKilled)
		{
			HardcoreMonstersKilled = other.HardcoreMonstersKilled;
		}
		if (other.classBarbarian_ != null)
		{
			if (classBarbarian_ == null)
			{
				ClassBarbarian = new ClassInfo();
			}
			ClassBarbarian.MergeFrom(other.ClassBarbarian);
		}
		if (other.classDemonhunter_ != null)
		{
			if (classDemonhunter_ == null)
			{
				ClassDemonhunter = new ClassInfo();
			}
			ClassDemonhunter.MergeFrom(other.ClassDemonhunter);
		}
		if (other.classMonk_ != null)
		{
			if (classMonk_ == null)
			{
				ClassMonk = new ClassInfo();
			}
			ClassMonk.MergeFrom(other.ClassMonk);
		}
		if (other.classWitchdoctor_ != null)
		{
			if (classWitchdoctor_ == null)
			{
				ClassWitchdoctor = new ClassInfo();
			}
			ClassWitchdoctor.MergeFrom(other.ClassWitchdoctor);
		}
		if (other.classWizard_ != null)
		{
			if (classWizard_ == null)
			{
				ClassWizard = new ClassInfo();
			}
			ClassWizard.MergeFrom(other.ClassWizard);
		}
		if (other.classCrusader_ != null)
		{
			if (classCrusader_ == null)
			{
				ClassCrusader = new ClassInfo();
			}
			ClassCrusader.MergeFrom(other.ClassCrusader);
		}
		if (other.classNecromancer_ != null)
		{
			if (classNecromancer_ == null)
			{
				ClassNecromancer = new ClassInfo();
			}
			ClassNecromancer.MergeFrom(other.ClassNecromancer);
		}
		if (other.HasPvpWins)
		{
			PvpWins = other.PvpWins;
		}
		if (other.HasPvpTakedowns)
		{
			PvpTakedowns = other.PvpTakedowns;
		}
		if (other.HasPvpDamage)
		{
			PvpDamage = other.PvpDamage;
		}
		if (other.HasSeasonId)
		{
			SeasonId = other.SeasonId;
		}
		if (other.HasHighestBossDifficulty5)
		{
			HighestBossDifficulty5 = other.HighestBossDifficulty5;
		}
		if (other.HasDeprecatedBestLadderParagonLevel)
		{
			DeprecatedBestLadderParagonLevel = other.DeprecatedBestLadderParagonLevel;
		}
		if (other.HasParagonLevel)
		{
			ParagonLevel = other.ParagonLevel;
		}
		if (other.HasParagonXpNext)
		{
			ParagonXpNext = other.ParagonXpNext;
		}
		seasons_.Add(other.seasons_);
		if (other.HasParagonLevelHardcore)
		{
			ParagonLevelHardcore = other.ParagonLevelHardcore;
		}
		if (other.HasParagonXpNextHardcore)
		{
			ParagonXpNextHardcore = other.ParagonXpNextHardcore;
		}
		if (other.HasBountiesCompleted)
		{
			BountiesCompleted = other.BountiesCompleted;
		}
		if (other.HasLootRunsCompleted)
		{
			LootRunsCompleted = other.LootRunsCompleted;
		}
		if (other.HasHighestLevel)
		{
			HighestLevel = other.HighestLevel;
		}
		if (other.HasBloodShardsCollected)
		{
			BloodShardsCollected = other.BloodShardsCollected;
		}
		heroes_.Add(other.heroes_);
		leaderboardErasWithScores_.Add(other.leaderboardErasWithScores_);
		if (other.HasNumFallenHeroes)
		{
			NumFallenHeroes = other.NumFallenHeroes;
		}
		if (other.HasSeasonJourneyRank)
		{
			SeasonJourneyRank = other.SeasonJourneyRank;
		}
		deletedHeroes_.Add(other.deletedHeroes_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				DeprecatedHighestDifficulty = input.ReadUInt32();
				break;
			case 16u:
				HighestBossDifficulty1 = input.ReadUInt32();
				break;
			case 24u:
				HighestBossDifficulty2 = input.ReadUInt32();
				break;
			case 32u:
				HighestBossDifficulty3 = input.ReadUInt32();
				break;
			case 40u:
				HighestBossDifficulty4 = input.ReadUInt32();
				break;
			case 48u:
				MonstersKilled = input.ReadUInt64();
				break;
			case 56u:
				ElitesKilled = input.ReadUInt64();
				break;
			case 64u:
				GoldCollected = input.ReadUInt64();
				break;
			case 72u:
				HighestHardcoreLevel = input.ReadUInt64();
				break;
			case 80u:
				HardcoreMonstersKilled = input.ReadUInt64();
				break;
			case 90u:
				if (classBarbarian_ == null)
				{
					ClassBarbarian = new ClassInfo();
				}
				input.ReadMessage(ClassBarbarian);
				break;
			case 98u:
				if (classDemonhunter_ == null)
				{
					ClassDemonhunter = new ClassInfo();
				}
				input.ReadMessage(ClassDemonhunter);
				break;
			case 106u:
				if (classMonk_ == null)
				{
					ClassMonk = new ClassInfo();
				}
				input.ReadMessage(ClassMonk);
				break;
			case 114u:
				if (classWitchdoctor_ == null)
				{
					ClassWitchdoctor = new ClassInfo();
				}
				input.ReadMessage(ClassWitchdoctor);
				break;
			case 122u:
				if (classWizard_ == null)
				{
					ClassWizard = new ClassInfo();
				}
				input.ReadMessage(ClassWizard);
				break;
			case 130u:
				if (classCrusader_ == null)
				{
					ClassCrusader = new ClassInfo();
				}
				input.ReadMessage(ClassCrusader);
				break;
			case 138u:
				if (classNecromancer_ == null)
				{
					ClassNecromancer = new ClassInfo();
				}
				input.ReadMessage(ClassNecromancer);
				break;
			case 144u:
				PvpWins = input.ReadUInt32();
				break;
			case 152u:
				PvpTakedowns = input.ReadUInt32();
				break;
			case 160u:
				PvpDamage = input.ReadUInt64();
				break;
			case 168u:
				SeasonId = input.ReadUInt32();
				break;
			case 176u:
				HighestBossDifficulty5 = input.ReadUInt32();
				break;
			case 184u:
				DeprecatedBestLadderParagonLevel = input.ReadUInt32();
				break;
			case 192u:
				ParagonLevel = input.ReadUInt32();
				break;
			case 200u:
				ParagonXpNext = input.ReadUInt64();
				break;
			case 208u:
			case 210u:
				seasons_.AddEntriesFrom(ref input, _repeated_seasons_codec);
				break;
			case 216u:
				ParagonLevelHardcore = input.ReadUInt32();
				break;
			case 224u:
				ParagonXpNextHardcore = input.ReadUInt64();
				break;
			case 232u:
				BountiesCompleted = input.ReadUInt32();
				break;
			case 240u:
				LootRunsCompleted = input.ReadUInt32();
				break;
			case 248u:
				HighestLevel = input.ReadUInt64();
				break;
			case 256u:
				BloodShardsCollected = input.ReadUInt64();
				break;
			case 274u:
				heroes_.AddEntriesFrom(ref input, _repeated_heroes_codec);
				break;
			case 280u:
			case 282u:
				leaderboardErasWithScores_.AddEntriesFrom(ref input, _repeated_leaderboardErasWithScores_codec);
				break;
			case 288u:
				NumFallenHeroes = input.ReadUInt32();
				break;
			case 296u:
				SeasonJourneyRank = input.ReadUInt64();
				break;
			case 304u:
			case 306u:
				deletedHeroes_.AddEntriesFrom(ref input, _repeated_deletedHeroes_codec);
				break;
			}
		}
	}
}
