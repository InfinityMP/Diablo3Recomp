using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Hero;
using D3.OnlineService;
using D3.Profile;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Console;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HeroInfo : IMessage<HeroInfo>, IMessage, IEquatable<HeroInfo>, IDeepCloneable<HeroInfo>, IBufferMessage
{
	private static readonly MessageParser<HeroInfo> _parser = new MessageParser<HeroInfo>(() => new HeroInfo());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HeroIdFieldNumber = 1;

	private EntityId heroId_;

	public const int HeroNameFieldNumber = 2;

	private static readonly string HeroNameDefaultValue = "";

	private string heroName_;

	public const int GbidClassFieldNumber = 3;

	private static readonly int GbidClassDefaultValue = 0;

	private int gbidClass_;

	public const int LevelFieldNumber = 4;

	private static readonly int LevelDefaultValue = 0;

	private int level_;

	public const int AltLevelFieldNumber = 5;

	private static readonly int AltLevelDefaultValue = 0;

	private int altLevel_;

	public const int PlayerFlagsFieldNumber = 6;

	private static readonly uint PlayerFlagsDefaultValue = 0u;

	private uint playerFlags_;

	public const int LastPlayedActFieldNumber = 7;

	private static readonly int LastPlayedActDefaultValue = 0;

	private int lastPlayedAct_;

	public const int LastPlayedDifficultyDeprecatedFieldNumber = 8;

	private static readonly int LastPlayedDifficultyDeprecatedDefaultValue = 0;

	private int lastPlayedDifficultyDeprecated_;

	public const int VisualEquipmentFieldNumber = 9;

	private VisualEquipment visualEquipment_;

	public const int CreateTimeFieldNumber = 10;

	private static readonly uint CreateTimeDefaultValue = 0u;

	private uint createTime_;

	public const int FilenameFieldNumber = 11;

	private static readonly string FilenameDefaultValue = "";

	private string filename_;

	public const int DeathTimeFieldNumber = 12;

	private static readonly uint DeathTimeDefaultValue = 0u;

	private uint deathTime_;

	public const int KillerInfoFieldNumber = 13;

	private KillerInfo killerInfo_;

	public const int KillerNameFieldNumber = 19;

	private static readonly string KillerNameDefaultValue = "";

	private string killerName_;

	public const int MonstersKilledFieldNumber = 14;

	private static readonly ulong MonstersKilledDefaultValue = 0uL;

	private ulong monstersKilled_;

	public const int ElitesKilledFieldNumber = 16;

	private static readonly ulong ElitesKilledDefaultValue = 0uL;

	private ulong elitesKilled_;

	public const int GoldCollectedFieldNumber = 15;

	private static readonly ulong GoldCollectedDefaultValue = 0uL;

	private ulong goldCollected_;

	public const int TimePlayedFieldNumber = 17;

	private static readonly uint TimePlayedDefaultValue = 0u;

	private uint timePlayed_;

	public const int HighestUnlockedDifficultyDeprecatedFieldNumber = 18;

	private static readonly int HighestUnlockedDifficultyDeprecatedDefaultValue = 0;

	private int highestUnlockedDifficultyDeprecated_;

	public const int SeasonCreatedFieldNumber = 20;

	private static readonly uint SeasonCreatedDefaultValue = 0u;

	private uint seasonCreated_;

	public const int PlayerFlags2FieldNumber = 21;

	private static readonly uint PlayerFlags2DefaultValue = 0u;

	private uint playerFlags2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HeroInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConsoleReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string HeroName
	{
		get
		{
			return heroName_ ?? HeroNameDefaultValue;
		}
		set
		{
			heroName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroName => heroName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GbidClass
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbidClass_;
			}
			return GbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidClass => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return level_;
			}
			return LevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLevel => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AltLevel
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return altLevel_;
			}
			return AltLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			altLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAltLevel => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PlayerFlags
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return playerFlags_;
			}
			return PlayerFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			playerFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayerFlags => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedAct
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return lastPlayedAct_;
			}
			return LastPlayedActDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			lastPlayedAct_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedAct => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return lastPlayedDifficultyDeprecated_;
			}
			return LastPlayedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			lastPlayedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedDifficultyDeprecated => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualEquipment VisualEquipment
	{
		get
		{
			return visualEquipment_;
		}
		set
		{
			visualEquipment_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Filename
	{
		get
		{
			return filename_ ?? FilenameDefaultValue;
		}
		set
		{
			filename_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilename => filename_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeathTime
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return deathTime_;
			}
			return DeathTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			deathTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeathTime => (_hasBits0 & 0x80) != 0;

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
	public string KillerName
	{
		get
		{
			return killerName_ ?? KillerNameDefaultValue;
		}
		set
		{
			killerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKillerName => killerName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MonstersKilled
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return monstersKilled_;
			}
			return MonstersKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			monstersKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMonstersKilled => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ElitesKilled
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return elitesKilled_;
			}
			return ElitesKilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			elitesKilled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasElitesKilled => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GoldCollected
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return goldCollected_;
			}
			return GoldCollectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			goldCollected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGoldCollected => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TimePlayed
	{
		get
		{
			if ((_hasBits0 & 0x800) != 0)
			{
				return timePlayed_;
			}
			return TimePlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			timePlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimePlayed => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestUnlockedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x1000) != 0)
			{
				return highestUnlockedDifficultyDeprecated_;
			}
			return HighestUnlockedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			highestUnlockedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestUnlockedDifficultyDeprecated => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonCreated
	{
		get
		{
			if ((_hasBits0 & 0x2000) != 0)
			{
				return seasonCreated_;
			}
			return SeasonCreatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			seasonCreated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonCreated => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PlayerFlags2
	{
		get
		{
			if ((_hasBits0 & 0x4000) != 0)
			{
				return playerFlags2_;
			}
			return PlayerFlags2DefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			playerFlags2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayerFlags2 => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroInfo(HeroInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		heroId_ = ((other.heroId_ != null) ? other.heroId_.Clone() : null);
		heroName_ = other.heroName_;
		gbidClass_ = other.gbidClass_;
		level_ = other.level_;
		altLevel_ = other.altLevel_;
		playerFlags_ = other.playerFlags_;
		lastPlayedAct_ = other.lastPlayedAct_;
		lastPlayedDifficultyDeprecated_ = other.lastPlayedDifficultyDeprecated_;
		visualEquipment_ = ((other.visualEquipment_ != null) ? other.visualEquipment_.Clone() : null);
		createTime_ = other.createTime_;
		filename_ = other.filename_;
		deathTime_ = other.deathTime_;
		killerInfo_ = ((other.killerInfo_ != null) ? other.killerInfo_.Clone() : null);
		killerName_ = other.killerName_;
		monstersKilled_ = other.monstersKilled_;
		elitesKilled_ = other.elitesKilled_;
		goldCollected_ = other.goldCollected_;
		timePlayed_ = other.timePlayed_;
		highestUnlockedDifficultyDeprecated_ = other.highestUnlockedDifficultyDeprecated_;
		seasonCreated_ = other.seasonCreated_;
		playerFlags2_ = other.playerFlags2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroInfo Clone()
	{
		return new HeroInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroName()
	{
		heroName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidClass()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLevel()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAltLevel()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayerFlags()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedAct()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedDifficultyDeprecated()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilename()
	{
		filename_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeathTime()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKillerName()
	{
		killerName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMonstersKilled()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearElitesKilled()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGoldCollected()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimePlayed()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestUnlockedDifficultyDeprecated()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonCreated()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayerFlags2()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HeroInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HeroInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HeroId, other.HeroId))
		{
			return false;
		}
		if (HeroName != other.HeroName)
		{
			return false;
		}
		if (GbidClass != other.GbidClass)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (AltLevel != other.AltLevel)
		{
			return false;
		}
		if (PlayerFlags != other.PlayerFlags)
		{
			return false;
		}
		if (LastPlayedAct != other.LastPlayedAct)
		{
			return false;
		}
		if (LastPlayedDifficultyDeprecated != other.LastPlayedDifficultyDeprecated)
		{
			return false;
		}
		if (!object.Equals(VisualEquipment, other.VisualEquipment))
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (Filename != other.Filename)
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
		if (KillerName != other.KillerName)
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
		if (TimePlayed != other.TimePlayed)
		{
			return false;
		}
		if (HighestUnlockedDifficultyDeprecated != other.HighestUnlockedDifficultyDeprecated)
		{
			return false;
		}
		if (SeasonCreated != other.SeasonCreated)
		{
			return false;
		}
		if (PlayerFlags2 != other.PlayerFlags2)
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
		if (heroId_ != null)
		{
			num ^= HeroId.GetHashCode();
		}
		if (HasHeroName)
		{
			num ^= HeroName.GetHashCode();
		}
		if (HasGbidClass)
		{
			num ^= GbidClass.GetHashCode();
		}
		if (HasLevel)
		{
			num ^= Level.GetHashCode();
		}
		if (HasAltLevel)
		{
			num ^= AltLevel.GetHashCode();
		}
		if (HasPlayerFlags)
		{
			num ^= PlayerFlags.GetHashCode();
		}
		if (HasLastPlayedAct)
		{
			num ^= LastPlayedAct.GetHashCode();
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			num ^= LastPlayedDifficultyDeprecated.GetHashCode();
		}
		if (visualEquipment_ != null)
		{
			num ^= VisualEquipment.GetHashCode();
		}
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasFilename)
		{
			num ^= Filename.GetHashCode();
		}
		if (HasDeathTime)
		{
			num ^= DeathTime.GetHashCode();
		}
		if (killerInfo_ != null)
		{
			num ^= KillerInfo.GetHashCode();
		}
		if (HasKillerName)
		{
			num ^= KillerName.GetHashCode();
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
		if (HasTimePlayed)
		{
			num ^= TimePlayed.GetHashCode();
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			num ^= HighestUnlockedDifficultyDeprecated.GetHashCode();
		}
		if (HasSeasonCreated)
		{
			num ^= SeasonCreated.GetHashCode();
		}
		if (HasPlayerFlags2)
		{
			num ^= PlayerFlags2.GetHashCode();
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
		if (heroId_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(HeroId);
		}
		if (HasHeroName)
		{
			output.WriteRawTag(18);
			output.WriteString(HeroName);
		}
		if (HasGbidClass)
		{
			output.WriteRawTag(29);
			output.WriteSFixed32(GbidClass);
		}
		if (HasLevel)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(Level);
		}
		if (HasAltLevel)
		{
			output.WriteRawTag(40);
			output.WriteSInt32(AltLevel);
		}
		if (HasPlayerFlags)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(PlayerFlags);
		}
		if (HasLastPlayedAct)
		{
			output.WriteRawTag(56);
			output.WriteSInt32(LastPlayedAct);
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			output.WriteRawTag(64);
			output.WriteSInt32(LastPlayedDifficultyDeprecated);
		}
		if (visualEquipment_ != null)
		{
			output.WriteRawTag(74);
			output.WriteMessage(VisualEquipment);
		}
		if (HasCreateTime)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(CreateTime);
		}
		if (HasFilename)
		{
			output.WriteRawTag(90);
			output.WriteString(Filename);
		}
		if (HasDeathTime)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(DeathTime);
		}
		if (killerInfo_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(KillerInfo);
		}
		if (HasMonstersKilled)
		{
			output.WriteRawTag(112);
			output.WriteUInt64(MonstersKilled);
		}
		if (HasGoldCollected)
		{
			output.WriteRawTag(120);
			output.WriteUInt64(GoldCollected);
		}
		if (HasElitesKilled)
		{
			output.WriteRawTag(128, 1);
			output.WriteUInt64(ElitesKilled);
		}
		if (HasTimePlayed)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt32(TimePlayed);
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			output.WriteRawTag(144, 1);
			output.WriteSInt32(HighestUnlockedDifficultyDeprecated);
		}
		if (HasKillerName)
		{
			output.WriteRawTag(154, 1);
			output.WriteString(KillerName);
		}
		if (HasSeasonCreated)
		{
			output.WriteRawTag(160, 1);
			output.WriteUInt32(SeasonCreated);
		}
		if (HasPlayerFlags2)
		{
			output.WriteRawTag(168, 1);
			output.WriteUInt32(PlayerFlags2);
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
		if (heroId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HeroId);
		}
		if (HasHeroName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroName);
		}
		if (HasGbidClass)
		{
			num += 5;
		}
		if (HasLevel)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(Level);
		}
		if (HasAltLevel)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(AltLevel);
		}
		if (HasPlayerFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayerFlags);
		}
		if (HasLastPlayedAct)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedAct);
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedDifficultyDeprecated);
		}
		if (visualEquipment_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(VisualEquipment);
		}
		if (HasCreateTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (HasFilename)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Filename);
		}
		if (HasDeathTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeathTime);
		}
		if (killerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KillerInfo);
		}
		if (HasKillerName)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(KillerName);
		}
		if (HasMonstersKilled)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MonstersKilled);
		}
		if (HasElitesKilled)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(ElitesKilled);
		}
		if (HasGoldCollected)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GoldCollected);
		}
		if (HasTimePlayed)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(TimePlayed);
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(HighestUnlockedDifficultyDeprecated);
		}
		if (HasSeasonCreated)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(SeasonCreated);
		}
		if (HasPlayerFlags2)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PlayerFlags2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HeroInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.heroId_ != null)
		{
			if (heroId_ == null)
			{
				HeroId = new EntityId();
			}
			HeroId.MergeFrom(other.HeroId);
		}
		if (other.HasHeroName)
		{
			HeroName = other.HeroName;
		}
		if (other.HasGbidClass)
		{
			GbidClass = other.GbidClass;
		}
		if (other.HasLevel)
		{
			Level = other.Level;
		}
		if (other.HasAltLevel)
		{
			AltLevel = other.AltLevel;
		}
		if (other.HasPlayerFlags)
		{
			PlayerFlags = other.PlayerFlags;
		}
		if (other.HasLastPlayedAct)
		{
			LastPlayedAct = other.LastPlayedAct;
		}
		if (other.HasLastPlayedDifficultyDeprecated)
		{
			LastPlayedDifficultyDeprecated = other.LastPlayedDifficultyDeprecated;
		}
		if (other.visualEquipment_ != null)
		{
			if (visualEquipment_ == null)
			{
				VisualEquipment = new VisualEquipment();
			}
			VisualEquipment.MergeFrom(other.VisualEquipment);
		}
		if (other.HasCreateTime)
		{
			CreateTime = other.CreateTime;
		}
		if (other.HasFilename)
		{
			Filename = other.Filename;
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
		if (other.HasKillerName)
		{
			KillerName = other.KillerName;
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
		if (other.HasTimePlayed)
		{
			TimePlayed = other.TimePlayed;
		}
		if (other.HasHighestUnlockedDifficultyDeprecated)
		{
			HighestUnlockedDifficultyDeprecated = other.HighestUnlockedDifficultyDeprecated;
		}
		if (other.HasSeasonCreated)
		{
			SeasonCreated = other.SeasonCreated;
		}
		if (other.HasPlayerFlags2)
		{
			PlayerFlags2 = other.PlayerFlags2;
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
			case 10u:
				if (heroId_ == null)
				{
					HeroId = new EntityId();
				}
				input.ReadMessage(HeroId);
				break;
			case 18u:
				HeroName = input.ReadString();
				break;
			case 29u:
				GbidClass = input.ReadSFixed32();
				break;
			case 32u:
				Level = input.ReadSInt32();
				break;
			case 40u:
				AltLevel = input.ReadSInt32();
				break;
			case 48u:
				PlayerFlags = input.ReadUInt32();
				break;
			case 56u:
				LastPlayedAct = input.ReadSInt32();
				break;
			case 64u:
				LastPlayedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 74u:
				if (visualEquipment_ == null)
				{
					VisualEquipment = new VisualEquipment();
				}
				input.ReadMessage(VisualEquipment);
				break;
			case 80u:
				CreateTime = input.ReadUInt32();
				break;
			case 90u:
				Filename = input.ReadString();
				break;
			case 96u:
				DeathTime = input.ReadUInt32();
				break;
			case 106u:
				if (killerInfo_ == null)
				{
					KillerInfo = new KillerInfo();
				}
				input.ReadMessage(KillerInfo);
				break;
			case 112u:
				MonstersKilled = input.ReadUInt64();
				break;
			case 120u:
				GoldCollected = input.ReadUInt64();
				break;
			case 128u:
				ElitesKilled = input.ReadUInt64();
				break;
			case 136u:
				TimePlayed = input.ReadUInt32();
				break;
			case 144u:
				HighestUnlockedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 154u:
				KillerName = input.ReadString();
				break;
			case 160u:
				SeasonCreated = input.ReadUInt32();
				break;
			case 168u:
				PlayerFlags2 = input.ReadUInt32();
				break;
			}
		}
	}
}
