using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Items;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HeroProfile : IMessage<HeroProfile>, IMessage, IEquatable<HeroProfile>, IDeepCloneable<HeroProfile>, IBufferMessage
{
	private static readonly MessageParser<HeroProfile> _parser = new MessageParser<HeroProfile>(() => new HeroProfile());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MonstersKilledFieldNumber = 1;

	private static readonly ulong MonstersKilledDefaultValue = 0uL;

	private ulong monstersKilled_;

	public const int ElitesKilledFieldNumber = 2;

	private static readonly ulong ElitesKilledDefaultValue = 0uL;

	private ulong elitesKilled_;

	public const int GoldCollectedFieldNumber = 3;

	private static readonly ulong GoldCollectedDefaultValue = 0uL;

	private ulong goldCollected_;

	public const int HighestLevelFieldNumber = 4;

	private static readonly uint HighestLevelDefaultValue = 0u;

	private uint highestLevel_;

	public const int DeprecatedHighestDifficultyFieldNumber = 5;

	private static readonly uint DeprecatedHighestDifficultyDefaultValue = 0u;

	private uint deprecatedHighestDifficulty_;

	public const int CreateTimeFieldNumber = 6;

	private static readonly uint CreateTimeDefaultValue = 0u;

	private uint createTime_;

	public const int HardcoreFieldNumber = 7;

	private static readonly bool HardcoreDefaultValue = false;

	private bool hardcore_;

	public const int StrengthFieldNumber = 8;

	private static readonly uint StrengthDefaultValue = 0u;

	private uint strength_;

	public const int DexterityFieldNumber = 9;

	private static readonly uint DexterityDefaultValue = 0u;

	private uint dexterity_;

	public const int IntelligenceFieldNumber = 10;

	private static readonly uint IntelligenceDefaultValue = 0u;

	private uint intelligence_;

	public const int VitalityFieldNumber = 11;

	private static readonly uint VitalityDefaultValue = 0u;

	private uint vitality_;

	public const int DeprecatedArmorFieldNumber = 12;

	private static readonly uint DeprecatedArmorDefaultValue = 0u;

	private uint deprecatedArmor_;

	public const int DpsFieldNumber = 13;

	private static readonly float DpsDefaultValue = 0f;

	private float dps_;

	public const int ResistArcaneFieldNumber = 14;

	private static readonly uint ResistArcaneDefaultValue = 0u;

	private uint resistArcane_;

	public const int ResistFireFieldNumber = 15;

	private static readonly uint ResistFireDefaultValue = 0u;

	private uint resistFire_;

	public const int ResistLightningFieldNumber = 16;

	private static readonly uint ResistLightningDefaultValue = 0u;

	private uint resistLightning_;

	public const int ResistPoisonFieldNumber = 17;

	private static readonly uint ResistPoisonDefaultValue = 0u;

	private uint resistPoison_;

	public const int ResistColdFieldNumber = 18;

	private static readonly uint ResistColdDefaultValue = 0u;

	private uint resistCold_;

	public const int EquipmentFieldNumber = 19;

	private ItemList equipment_;

	public const int SnoActiveSkillsFieldNumber = 20;

	private SkillsWithRunes snoActiveSkills_;

	public const int SnoTraitsFieldNumber = 21;

	private PassiveSkills snoTraits_;

	public const int DeathTimeFieldNumber = 22;

	private static readonly uint DeathTimeDefaultValue = 0u;

	private uint deathTime_;

	public const int KillerInfoFieldNumber = 23;

	private KillerInfo killerInfo_;

	public const int SnoKillLocationFieldNumber = 24;

	private static readonly uint SnoKillLocationDefaultValue = 0u;

	private uint snoKillLocation_;

	public const int HeroIdFieldNumber = 27;

	private EntityId heroId_;

	public const int DeprecatedDamageIncreaseFieldNumber = 28;

	private static readonly float DeprecatedDamageIncreaseDefaultValue = 0f;

	private float deprecatedDamageIncrease_;

	public const int DeprecatedCritChanceFieldNumber = 29;

	private static readonly float DeprecatedCritChanceDefaultValue = 0f;

	private float deprecatedCritChance_;

	public const int DeprecatedDamageReductionFieldNumber = 30;

	private static readonly float DeprecatedDamageReductionDefaultValue = 0f;

	private float deprecatedDamageReduction_;

	public const int DeprecatedLifeFieldNumber = 31;

	private static readonly uint DeprecatedLifeDefaultValue = 0u;

	private uint deprecatedLife_;

	public const int PvpGloryFieldNumber = 35;

	private static readonly uint PvpGloryDefaultValue = 0u;

	private uint pvpGlory_;

	public const int PvpWinsFieldNumber = 36;

	private static readonly uint PvpWinsDefaultValue = 0u;

	private uint pvpWins_;

	public const int PvpTakedownsFieldNumber = 37;

	private static readonly uint PvpTakedownsDefaultValue = 0u;

	private uint pvpTakedowns_;

	public const int PvpDamageFieldNumber = 38;

	private static readonly ulong PvpDamageDefaultValue = 0uL;

	private ulong pvpDamage_;

	public const int ToughnessFieldNumber = 39;

	private static readonly float ToughnessDefaultValue = 0f;

	private float toughness_;

	public const int HealingFieldNumber = 40;

	private static readonly float HealingDefaultValue = 0f;

	private float healing_;

	public const int LegendaryPowersFieldNumber = 41;

	private LegendaryPowers legendaryPowers_;

	public const int AltLevelAtDeathFieldNumber = 42;

	private static readonly int AltLevelAtDeathDefaultValue = 0;

	private int altLevelAtDeath_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HeroProfile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[8];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MonstersKilled
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return monstersKilled_;
			}
			return MonstersKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			monstersKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMonstersKilled => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ElitesKilled
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return elitesKilled_;
			}
			return ElitesKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			elitesKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasElitesKilled => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GoldCollected
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return goldCollected_;
			}
			return GoldCollectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			goldCollected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGoldCollected => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestLevel
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return highestLevel_;
			}
			return HighestLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			highestLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestLevel => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedHighestDifficulty
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return deprecatedHighestDifficulty_;
			}
			return DeprecatedHighestDifficultyDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			deprecatedHighestDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedHighestDifficulty => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Hardcore
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return hardcore_;
			}
			return HardcoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			hardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHardcore => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Strength
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return strength_;
			}
			return StrengthDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			strength_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStrength => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Dexterity
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return dexterity_;
			}
			return DexterityDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			dexterity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDexterity => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Intelligence
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return intelligence_;
			}
			return IntelligenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			intelligence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIntelligence => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Vitality
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return vitality_;
			}
			return VitalityDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			vitality_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVitality => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedArmor
	{
		get
		{
			if ((_hasBits0 & 0x800) != 0)
			{
				return deprecatedArmor_;
			}
			return DeprecatedArmorDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			deprecatedArmor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedArmor => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dps
	{
		get
		{
			if ((_hasBits0 & 0x1000) != 0)
			{
				return dps_;
			}
			return DpsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			dps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDps => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ResistArcane
	{
		get
		{
			if ((_hasBits0 & 0x2000) != 0)
			{
				return resistArcane_;
			}
			return ResistArcaneDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			resistArcane_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResistArcane => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ResistFire
	{
		get
		{
			if ((_hasBits0 & 0x4000) != 0)
			{
				return resistFire_;
			}
			return ResistFireDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			resistFire_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResistFire => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ResistLightning
	{
		get
		{
			if ((_hasBits0 & 0x8000) != 0)
			{
				return resistLightning_;
			}
			return ResistLightningDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			resistLightning_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResistLightning => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ResistPoison
	{
		get
		{
			if ((_hasBits0 & 0x10000) != 0)
			{
				return resistPoison_;
			}
			return ResistPoisonDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			resistPoison_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResistPoison => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ResistCold
	{
		get
		{
			if ((_hasBits0 & 0x20000) != 0)
			{
				return resistCold_;
			}
			return ResistColdDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			resistCold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResistCold => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemList Equipment
	{
		get
		{
			return equipment_;
		}
		set
		{
			equipment_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillsWithRunes SnoActiveSkills
	{
		get
		{
			return snoActiveSkills_;
		}
		set
		{
			snoActiveSkills_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkills SnoTraits
	{
		get
		{
			return snoTraits_;
		}
		set
		{
			snoTraits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeathTime
	{
		get
		{
			if ((_hasBits0 & 0x40000) != 0)
			{
				return deathTime_;
			}
			return DeathTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			deathTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeathTime => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillerInfo KillerInfo
	{
		get
		{
			return killerInfo_;
		}
		set
		{
			killerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SnoKillLocation
	{
		get
		{
			if ((_hasBits0 & 0x80000) != 0)
			{
				return snoKillLocation_;
			}
			return SnoKillLocationDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			snoKillLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoKillLocation => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId HeroId
	{
		get
		{
			return heroId_;
		}
		set
		{
			heroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DeprecatedDamageIncrease
	{
		get
		{
			if ((_hasBits0 & 0x100000) != 0)
			{
				return deprecatedDamageIncrease_;
			}
			return DeprecatedDamageIncreaseDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			deprecatedDamageIncrease_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedDamageIncrease => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DeprecatedCritChance
	{
		get
		{
			if ((_hasBits0 & 0x200000) != 0)
			{
				return deprecatedCritChance_;
			}
			return DeprecatedCritChanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			deprecatedCritChance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedCritChance => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DeprecatedDamageReduction
	{
		get
		{
			if ((_hasBits0 & 0x400000) != 0)
			{
				return deprecatedDamageReduction_;
			}
			return DeprecatedDamageReductionDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			deprecatedDamageReduction_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedDamageReduction => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedLife
	{
		get
		{
			if ((_hasBits0 & 0x800000) != 0)
			{
				return deprecatedLife_;
			}
			return DeprecatedLifeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			deprecatedLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedLife => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpGlory
	{
		get
		{
			if ((_hasBits0 & 0x1000000) != 0)
			{
				return pvpGlory_;
			}
			return PvpGloryDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			pvpGlory_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpGlory => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpWins
	{
		get
		{
			if ((_hasBits0 & 0x2000000) != 0)
			{
				return pvpWins_;
			}
			return PvpWinsDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			pvpWins_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpWins => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpTakedowns
	{
		get
		{
			if ((_hasBits0 & 0x4000000) != 0)
			{
				return pvpTakedowns_;
			}
			return PvpTakedownsDefaultValue;
		}
		set
		{
			_hasBits0 |= 67108864;
			pvpTakedowns_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpTakedowns => (_hasBits0 & 0x4000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PvpDamage
	{
		get
		{
			if ((_hasBits0 & 0x8000000) != 0)
			{
				return pvpDamage_;
			}
			return PvpDamageDefaultValue;
		}
		set
		{
			_hasBits0 |= 134217728;
			pvpDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpDamage => (_hasBits0 & 0x8000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Toughness
	{
		get
		{
			if ((_hasBits0 & 0x10000000) != 0)
			{
				return toughness_;
			}
			return ToughnessDefaultValue;
		}
		set
		{
			_hasBits0 |= 268435456;
			toughness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasToughness => (_hasBits0 & 0x10000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Healing
	{
		get
		{
			if ((_hasBits0 & 0x20000000) != 0)
			{
				return healing_;
			}
			return HealingDefaultValue;
		}
		set
		{
			_hasBits0 |= 536870912;
			healing_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHealing => (_hasBits0 & 0x20000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LegendaryPowers LegendaryPowers
	{
		get
		{
			return legendaryPowers_;
		}
		set
		{
			legendaryPowers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AltLevelAtDeath
	{
		get
		{
			if ((_hasBits0 & 0x40000000) != 0)
			{
				return altLevelAtDeath_;
			}
			return AltLevelAtDeathDefaultValue;
		}
		set
		{
			_hasBits0 |= 1073741824;
			altLevelAtDeath_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAltLevelAtDeath => (_hasBits0 & 0x40000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroProfile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroProfile(HeroProfile other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		monstersKilled_ = other.monstersKilled_;
		elitesKilled_ = other.elitesKilled_;
		goldCollected_ = other.goldCollected_;
		highestLevel_ = other.highestLevel_;
		deprecatedHighestDifficulty_ = other.deprecatedHighestDifficulty_;
		createTime_ = other.createTime_;
		hardcore_ = other.hardcore_;
		strength_ = other.strength_;
		dexterity_ = other.dexterity_;
		intelligence_ = other.intelligence_;
		vitality_ = other.vitality_;
		deprecatedArmor_ = other.deprecatedArmor_;
		dps_ = other.dps_;
		resistArcane_ = other.resistArcane_;
		resistFire_ = other.resistFire_;
		resistLightning_ = other.resistLightning_;
		resistPoison_ = other.resistPoison_;
		resistCold_ = other.resistCold_;
		equipment_ = ((other.equipment_ != null) ? other.equipment_.Clone() : null);
		snoActiveSkills_ = ((other.snoActiveSkills_ != null) ? other.snoActiveSkills_.Clone() : null);
		snoTraits_ = ((other.snoTraits_ != null) ? other.snoTraits_.Clone() : null);
		deathTime_ = other.deathTime_;
		killerInfo_ = ((other.killerInfo_ != null) ? other.killerInfo_.Clone() : null);
		snoKillLocation_ = other.snoKillLocation_;
		heroId_ = ((other.heroId_ != null) ? other.heroId_.Clone() : null);
		deprecatedDamageIncrease_ = other.deprecatedDamageIncrease_;
		deprecatedCritChance_ = other.deprecatedCritChance_;
		deprecatedDamageReduction_ = other.deprecatedDamageReduction_;
		deprecatedLife_ = other.deprecatedLife_;
		pvpGlory_ = other.pvpGlory_;
		pvpWins_ = other.pvpWins_;
		pvpTakedowns_ = other.pvpTakedowns_;
		pvpDamage_ = other.pvpDamage_;
		toughness_ = other.toughness_;
		healing_ = other.healing_;
		legendaryPowers_ = ((other.legendaryPowers_ != null) ? other.legendaryPowers_.Clone() : null);
		altLevelAtDeath_ = other.altLevelAtDeath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroProfile Clone()
	{
		return new HeroProfile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMonstersKilled()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearElitesKilled()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGoldCollected()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestLevel()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedHighestDifficulty()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHardcore()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStrength()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDexterity()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIntelligence()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVitality()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedArmor()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDps()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResistArcane()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResistFire()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResistLightning()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResistPoison()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResistCold()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeathTime()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoKillLocation()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedDamageIncrease()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedCritChance()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedDamageReduction()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedLife()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpGlory()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpWins()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpTakedowns()
	{
		_hasBits0 &= -67108865;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpDamage()
	{
		_hasBits0 &= -134217729;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearToughness()
	{
		_hasBits0 &= -268435457;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHealing()
	{
		_hasBits0 &= -536870913;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAltLevelAtDeath()
	{
		_hasBits0 &= -1073741825;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HeroProfile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HeroProfile other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (HighestLevel != other.HighestLevel)
		{
			return false;
		}
		if (DeprecatedHighestDifficulty != other.DeprecatedHighestDifficulty)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (Hardcore != other.Hardcore)
		{
			return false;
		}
		if (Strength != other.Strength)
		{
			return false;
		}
		if (Dexterity != other.Dexterity)
		{
			return false;
		}
		if (Intelligence != other.Intelligence)
		{
			return false;
		}
		if (Vitality != other.Vitality)
		{
			return false;
		}
		if (DeprecatedArmor != other.DeprecatedArmor)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dps, other.Dps))
		{
			return false;
		}
		if (ResistArcane != other.ResistArcane)
		{
			return false;
		}
		if (ResistFire != other.ResistFire)
		{
			return false;
		}
		if (ResistLightning != other.ResistLightning)
		{
			return false;
		}
		if (ResistPoison != other.ResistPoison)
		{
			return false;
		}
		if (ResistCold != other.ResistCold)
		{
			return false;
		}
		if (!object.Equals(Equipment, other.Equipment))
		{
			return false;
		}
		if (!object.Equals(SnoActiveSkills, other.SnoActiveSkills))
		{
			return false;
		}
		if (!object.Equals(SnoTraits, other.SnoTraits))
		{
			return false;
		}
		if (DeathTime != other.DeathTime)
		{
			return false;
		}
		if (!object.Equals(KillerInfo, other.KillerInfo))
		{
			return false;
		}
		if (SnoKillLocation != other.SnoKillLocation)
		{
			return false;
		}
		if (!object.Equals(HeroId, other.HeroId))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DeprecatedDamageIncrease, other.DeprecatedDamageIncrease))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DeprecatedCritChance, other.DeprecatedCritChance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DeprecatedDamageReduction, other.DeprecatedDamageReduction))
		{
			return false;
		}
		if (DeprecatedLife != other.DeprecatedLife)
		{
			return false;
		}
		if (PvpGlory != other.PvpGlory)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Toughness, other.Toughness))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Healing, other.Healing))
		{
			return false;
		}
		if (!object.Equals(LegendaryPowers, other.LegendaryPowers))
		{
			return false;
		}
		if (AltLevelAtDeath != other.AltLevelAtDeath)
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
		if (HasHighestLevel)
		{
			num ^= HighestLevel.GetHashCode();
		}
		if (HasDeprecatedHighestDifficulty)
		{
			num ^= DeprecatedHighestDifficulty.GetHashCode();
		}
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasHardcore)
		{
			num ^= Hardcore.GetHashCode();
		}
		if (HasStrength)
		{
			num ^= Strength.GetHashCode();
		}
		if (HasDexterity)
		{
			num ^= Dexterity.GetHashCode();
		}
		if (HasIntelligence)
		{
			num ^= Intelligence.GetHashCode();
		}
		if (HasVitality)
		{
			num ^= Vitality.GetHashCode();
		}
		if (HasDeprecatedArmor)
		{
			num ^= DeprecatedArmor.GetHashCode();
		}
		if (HasDps)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dps);
		}
		if (HasResistArcane)
		{
			num ^= ResistArcane.GetHashCode();
		}
		if (HasResistFire)
		{
			num ^= ResistFire.GetHashCode();
		}
		if (HasResistLightning)
		{
			num ^= ResistLightning.GetHashCode();
		}
		if (HasResistPoison)
		{
			num ^= ResistPoison.GetHashCode();
		}
		if (HasResistCold)
		{
			num ^= ResistCold.GetHashCode();
		}
		if (equipment_ != null)
		{
			num ^= Equipment.GetHashCode();
		}
		if (snoActiveSkills_ != null)
		{
			num ^= SnoActiveSkills.GetHashCode();
		}
		if (snoTraits_ != null)
		{
			num ^= SnoTraits.GetHashCode();
		}
		if (HasDeathTime)
		{
			num ^= DeathTime.GetHashCode();
		}
		if (killerInfo_ != null)
		{
			num ^= KillerInfo.GetHashCode();
		}
		if (HasSnoKillLocation)
		{
			num ^= SnoKillLocation.GetHashCode();
		}
		if (heroId_ != null)
		{
			num ^= HeroId.GetHashCode();
		}
		if (HasDeprecatedDamageIncrease)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DeprecatedDamageIncrease);
		}
		if (HasDeprecatedCritChance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DeprecatedCritChance);
		}
		if (HasDeprecatedDamageReduction)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DeprecatedDamageReduction);
		}
		if (HasDeprecatedLife)
		{
			num ^= DeprecatedLife.GetHashCode();
		}
		if (HasPvpGlory)
		{
			num ^= PvpGlory.GetHashCode();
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
		if (HasToughness)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Toughness);
		}
		if (HasHealing)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Healing);
		}
		if (legendaryPowers_ != null)
		{
			num ^= LegendaryPowers.GetHashCode();
		}
		if (HasAltLevelAtDeath)
		{
			num ^= AltLevelAtDeath.GetHashCode();
		}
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
		if (HasMonstersKilled)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MonstersKilled);
		}
		if (HasElitesKilled)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(ElitesKilled);
		}
		if (HasGoldCollected)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(GoldCollected);
		}
		if (HasHighestLevel)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(HighestLevel);
		}
		if (HasDeprecatedHighestDifficulty)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(DeprecatedHighestDifficulty);
		}
		if (HasCreateTime)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(CreateTime);
		}
		if (HasHardcore)
		{
			output.WriteRawTag(56);
			output.WriteBool(Hardcore);
		}
		if (HasStrength)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(Strength);
		}
		if (HasDexterity)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(Dexterity);
		}
		if (HasIntelligence)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(Intelligence);
		}
		if (HasVitality)
		{
			output.WriteRawTag(88);
			output.WriteUInt32(Vitality);
		}
		if (HasDeprecatedArmor)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(DeprecatedArmor);
		}
		if (HasDps)
		{
			output.WriteRawTag(109);
			output.WriteFloat(Dps);
		}
		if (HasResistArcane)
		{
			output.WriteRawTag(112);
			output.WriteUInt32(ResistArcane);
		}
		if (HasResistFire)
		{
			output.WriteRawTag(120);
			output.WriteUInt32(ResistFire);
		}
		if (HasResistLightning)
		{
			output.WriteRawTag(128, 1);
			output.WriteUInt32(ResistLightning);
		}
		if (HasResistPoison)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt32(ResistPoison);
		}
		if (HasResistCold)
		{
			output.WriteRawTag(144, 1);
			output.WriteUInt32(ResistCold);
		}
		if (equipment_ != null)
		{
			output.WriteRawTag(154, 1);
			output.WriteMessage(Equipment);
		}
		if (snoActiveSkills_ != null)
		{
			output.WriteRawTag(162, 1);
			output.WriteMessage(SnoActiveSkills);
		}
		if (snoTraits_ != null)
		{
			output.WriteRawTag(170, 1);
			output.WriteMessage(SnoTraits);
		}
		if (HasDeathTime)
		{
			output.WriteRawTag(176, 1);
			output.WriteUInt32(DeathTime);
		}
		if (killerInfo_ != null)
		{
			output.WriteRawTag(186, 1);
			output.WriteMessage(KillerInfo);
		}
		if (HasSnoKillLocation)
		{
			output.WriteRawTag(192, 1);
			output.WriteUInt32(SnoKillLocation);
		}
		if (heroId_ != null)
		{
			output.WriteRawTag(218, 1);
			output.WriteMessage(HeroId);
		}
		if (HasDeprecatedDamageIncrease)
		{
			output.WriteRawTag(229, 1);
			output.WriteFloat(DeprecatedDamageIncrease);
		}
		if (HasDeprecatedCritChance)
		{
			output.WriteRawTag(237, 1);
			output.WriteFloat(DeprecatedCritChance);
		}
		if (HasDeprecatedDamageReduction)
		{
			output.WriteRawTag(245, 1);
			output.WriteFloat(DeprecatedDamageReduction);
		}
		if (HasDeprecatedLife)
		{
			output.WriteRawTag(248, 1);
			output.WriteUInt32(DeprecatedLife);
		}
		if (HasPvpGlory)
		{
			output.WriteRawTag(152, 2);
			output.WriteUInt32(PvpGlory);
		}
		if (HasPvpWins)
		{
			output.WriteRawTag(160, 2);
			output.WriteUInt32(PvpWins);
		}
		if (HasPvpTakedowns)
		{
			output.WriteRawTag(168, 2);
			output.WriteUInt32(PvpTakedowns);
		}
		if (HasPvpDamage)
		{
			output.WriteRawTag(176, 2);
			output.WriteUInt64(PvpDamage);
		}
		if (HasToughness)
		{
			output.WriteRawTag(189, 2);
			output.WriteFloat(Toughness);
		}
		if (HasHealing)
		{
			output.WriteRawTag(197, 2);
			output.WriteFloat(Healing);
		}
		if (legendaryPowers_ != null)
		{
			output.WriteRawTag(202, 2);
			output.WriteMessage(LegendaryPowers);
		}
		if (HasAltLevelAtDeath)
		{
			output.WriteRawTag(208, 2);
			output.WriteInt32(AltLevelAtDeath);
		}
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
		if (HasHighestLevel)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestLevel);
		}
		if (HasDeprecatedHighestDifficulty)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedHighestDifficulty);
		}
		if (HasCreateTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (HasHardcore)
		{
			num += 2;
		}
		if (HasStrength)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Strength);
		}
		if (HasDexterity)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Dexterity);
		}
		if (HasIntelligence)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Intelligence);
		}
		if (HasVitality)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Vitality);
		}
		if (HasDeprecatedArmor)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedArmor);
		}
		if (HasDps)
		{
			num += 5;
		}
		if (HasResistArcane)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ResistArcane);
		}
		if (HasResistFire)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ResistFire);
		}
		if (HasResistLightning)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ResistLightning);
		}
		if (HasResistPoison)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ResistPoison);
		}
		if (HasResistCold)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ResistCold);
		}
		if (equipment_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(Equipment);
		}
		if (snoActiveSkills_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(SnoActiveSkills);
		}
		if (snoTraits_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(SnoTraits);
		}
		if (HasDeathTime)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DeathTime);
		}
		if (killerInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KillerInfo);
		}
		if (HasSnoKillLocation)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(SnoKillLocation);
		}
		if (heroId_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HeroId);
		}
		if (HasDeprecatedDamageIncrease)
		{
			num += 6;
		}
		if (HasDeprecatedCritChance)
		{
			num += 6;
		}
		if (HasDeprecatedDamageReduction)
		{
			num += 6;
		}
		if (HasDeprecatedLife)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DeprecatedLife);
		}
		if (HasPvpGlory)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PvpGlory);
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
		if (HasToughness)
		{
			num += 6;
		}
		if (HasHealing)
		{
			num += 6;
		}
		if (legendaryPowers_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LegendaryPowers);
		}
		if (HasAltLevelAtDeath)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AltLevelAtDeath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HeroProfile other)
	{
		if (other == null)
		{
			return;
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
		if (other.HasHighestLevel)
		{
			HighestLevel = other.HighestLevel;
		}
		if (other.HasDeprecatedHighestDifficulty)
		{
			DeprecatedHighestDifficulty = other.DeprecatedHighestDifficulty;
		}
		if (other.HasCreateTime)
		{
			CreateTime = other.CreateTime;
		}
		if (other.HasHardcore)
		{
			Hardcore = other.Hardcore;
		}
		if (other.HasStrength)
		{
			Strength = other.Strength;
		}
		if (other.HasDexterity)
		{
			Dexterity = other.Dexterity;
		}
		if (other.HasIntelligence)
		{
			Intelligence = other.Intelligence;
		}
		if (other.HasVitality)
		{
			Vitality = other.Vitality;
		}
		if (other.HasDeprecatedArmor)
		{
			DeprecatedArmor = other.DeprecatedArmor;
		}
		if (other.HasDps)
		{
			Dps = other.Dps;
		}
		if (other.HasResistArcane)
		{
			ResistArcane = other.ResistArcane;
		}
		if (other.HasResistFire)
		{
			ResistFire = other.ResistFire;
		}
		if (other.HasResistLightning)
		{
			ResistLightning = other.ResistLightning;
		}
		if (other.HasResistPoison)
		{
			ResistPoison = other.ResistPoison;
		}
		if (other.HasResistCold)
		{
			ResistCold = other.ResistCold;
		}
		if (other.equipment_ != null)
		{
			if (equipment_ == null)
			{
				Equipment = new ItemList();
			}
			Equipment.MergeFrom(other.Equipment);
		}
		if (other.snoActiveSkills_ != null)
		{
			if (snoActiveSkills_ == null)
			{
				SnoActiveSkills = new SkillsWithRunes();
			}
			SnoActiveSkills.MergeFrom(other.SnoActiveSkills);
		}
		if (other.snoTraits_ != null)
		{
			if (snoTraits_ == null)
			{
				SnoTraits = new PassiveSkills();
			}
			SnoTraits.MergeFrom(other.SnoTraits);
		}
		if (other.HasDeathTime)
		{
			DeathTime = other.DeathTime;
		}
		if (other.killerInfo_ != null)
		{
			if (killerInfo_ == null)
			{
				KillerInfo = new KillerInfo();
			}
			KillerInfo.MergeFrom(other.KillerInfo);
		}
		if (other.HasSnoKillLocation)
		{
			SnoKillLocation = other.SnoKillLocation;
		}
		if (other.heroId_ != null)
		{
			if (heroId_ == null)
			{
				HeroId = new EntityId();
			}
			HeroId.MergeFrom(other.HeroId);
		}
		if (other.HasDeprecatedDamageIncrease)
		{
			DeprecatedDamageIncrease = other.DeprecatedDamageIncrease;
		}
		if (other.HasDeprecatedCritChance)
		{
			DeprecatedCritChance = other.DeprecatedCritChance;
		}
		if (other.HasDeprecatedDamageReduction)
		{
			DeprecatedDamageReduction = other.DeprecatedDamageReduction;
		}
		if (other.HasDeprecatedLife)
		{
			DeprecatedLife = other.DeprecatedLife;
		}
		if (other.HasPvpGlory)
		{
			PvpGlory = other.PvpGlory;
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
		if (other.HasToughness)
		{
			Toughness = other.Toughness;
		}
		if (other.HasHealing)
		{
			Healing = other.Healing;
		}
		if (other.legendaryPowers_ != null)
		{
			if (legendaryPowers_ == null)
			{
				LegendaryPowers = new LegendaryPowers();
			}
			LegendaryPowers.MergeFrom(other.LegendaryPowers);
		}
		if (other.HasAltLevelAtDeath)
		{
			AltLevelAtDeath = other.AltLevelAtDeath;
		}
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
				MonstersKilled = input.ReadUInt64();
				break;
			case 16u:
				ElitesKilled = input.ReadUInt64();
				break;
			case 24u:
				GoldCollected = input.ReadUInt64();
				break;
			case 32u:
				HighestLevel = input.ReadUInt32();
				break;
			case 40u:
				DeprecatedHighestDifficulty = input.ReadUInt32();
				break;
			case 48u:
				CreateTime = input.ReadUInt32();
				break;
			case 56u:
				Hardcore = input.ReadBool();
				break;
			case 64u:
				Strength = input.ReadUInt32();
				break;
			case 72u:
				Dexterity = input.ReadUInt32();
				break;
			case 80u:
				Intelligence = input.ReadUInt32();
				break;
			case 88u:
				Vitality = input.ReadUInt32();
				break;
			case 96u:
				DeprecatedArmor = input.ReadUInt32();
				break;
			case 109u:
				Dps = input.ReadFloat();
				break;
			case 112u:
				ResistArcane = input.ReadUInt32();
				break;
			case 120u:
				ResistFire = input.ReadUInt32();
				break;
			case 128u:
				ResistLightning = input.ReadUInt32();
				break;
			case 136u:
				ResistPoison = input.ReadUInt32();
				break;
			case 144u:
				ResistCold = input.ReadUInt32();
				break;
			case 154u:
				if (equipment_ == null)
				{
					Equipment = new ItemList();
				}
				input.ReadMessage(Equipment);
				break;
			case 162u:
				if (snoActiveSkills_ == null)
				{
					SnoActiveSkills = new SkillsWithRunes();
				}
				input.ReadMessage(SnoActiveSkills);
				break;
			case 170u:
				if (snoTraits_ == null)
				{
					SnoTraits = new PassiveSkills();
				}
				input.ReadMessage(SnoTraits);
				break;
			case 176u:
				DeathTime = input.ReadUInt32();
				break;
			case 186u:
				if (killerInfo_ == null)
				{
					KillerInfo = new KillerInfo();
				}
				input.ReadMessage(KillerInfo);
				break;
			case 192u:
				SnoKillLocation = input.ReadUInt32();
				break;
			case 218u:
				if (heroId_ == null)
				{
					HeroId = new EntityId();
				}
				input.ReadMessage(HeroId);
				break;
			case 229u:
				DeprecatedDamageIncrease = input.ReadFloat();
				break;
			case 237u:
				DeprecatedCritChance = input.ReadFloat();
				break;
			case 245u:
				DeprecatedDamageReduction = input.ReadFloat();
				break;
			case 248u:
				DeprecatedLife = input.ReadUInt32();
				break;
			case 280u:
				PvpGlory = input.ReadUInt32();
				break;
			case 288u:
				PvpWins = input.ReadUInt32();
				break;
			case 296u:
				PvpTakedowns = input.ReadUInt32();
				break;
			case 304u:
				PvpDamage = input.ReadUInt64();
				break;
			case 317u:
				Toughness = input.ReadFloat();
				break;
			case 325u:
				Healing = input.ReadFloat();
				break;
			case 330u:
				if (legendaryPowers_ == null)
				{
					LegendaryPowers = new LegendaryPowers();
				}
				input.ReadMessage(LegendaryPowers);
				break;
			case 336u:
				AltLevelAtDeath = input.ReadInt32();
				break;
			}
		}
	}
}
