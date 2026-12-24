using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Digest : IMessage<Digest>, IMessage, IEquatable<Digest>, IDeepCloneable<Digest>, IBufferMessage
{
	private static readonly MessageParser<Digest> _parser = new MessageParser<Digest>(() => new Digest());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VersionFieldNumber = 1;

	private static readonly uint VersionDefaultValue = 0u;

	private uint version_;

	public const int HeroIdFieldNumber = 2;

	private EntityId heroId_;

	public const int HeroNameFieldNumber = 3;

	private static readonly string HeroNameDefaultValue = "";

	private string heroName_;

	public const int GbidClassFieldNumber = 4;

	private static readonly int GbidClassDefaultValue = 0;

	private int gbidClass_;

	public const int LevelFieldNumber = 5;

	private static readonly int LevelDefaultValue = 0;

	private int level_;

	public const int PlayerFlagsFieldNumber = 6;

	private static readonly uint PlayerFlagsDefaultValue = 0u;

	private uint playerFlags_;

	public const int VisualEquipmentFieldNumber = 7;

	private VisualEquipment visualEquipment_;

	public const int QuestHistoryFieldNumber = 8;

	private static readonly FieldCodec<QuestHistoryEntry> _repeated_questHistory_codec = FieldCodec.ForMessage(66u, QuestHistoryEntry.Parser);

	private readonly RepeatedField<QuestHistoryEntry> questHistory_ = new RepeatedField<QuestHistoryEntry>();

	public const int LastPlayedActFieldNumber = 9;

	private static readonly int LastPlayedActDefaultValue = 0;

	private int lastPlayedAct_;

	public const int HighestUnlockedActFieldNumber = 10;

	private static readonly int HighestUnlockedActDefaultValue = 0;

	private int highestUnlockedAct_;

	public const int LastPlayedDifficultyDeprecatedFieldNumber = 11;

	private static readonly int LastPlayedDifficultyDeprecatedDefaultValue = 0;

	private int lastPlayedDifficultyDeprecated_;

	public const int HighestUnlockedDifficultyDeprecatedFieldNumber = 12;

	private static readonly int HighestUnlockedDifficultyDeprecatedDefaultValue = 0;

	private int highestUnlockedDifficultyDeprecated_;

	public const int LastPlayedQuestFieldNumber = 13;

	private static readonly int LastPlayedQuestDefaultValue = 0;

	private int lastPlayedQuest_;

	public const int LastPlayedQuestStepFieldNumber = 14;

	private static readonly int LastPlayedQuestStepDefaultValue = 0;

	private int lastPlayedQuestStep_;

	public const int TimePlayedFieldNumber = 15;

	private static readonly uint TimePlayedDefaultValue = 0u;

	private uint timePlayed_;

	public const int HighestCompletedDifficultyDeprecatedFieldNumber = 16;

	private static readonly int HighestCompletedDifficultyDeprecatedDefaultValue = -1;

	private int highestCompletedDifficultyDeprecated_;

	public const int CreateTimeFieldNumber = 17;

	private static readonly uint CreateTimeDefaultValue = 0u;

	private uint createTime_;

	public const int LastPlayedTimeFieldNumber = 18;

	private static readonly uint LastPlayedTimeDefaultValue = 0u;

	private uint lastPlayedTime_;

	public const int DeleteTimeFieldNumber = 19;

	private static readonly uint DeleteTimeDefaultValue = 0u;

	private uint deleteTime_;

	public const int HighestSoloRiftCompletedFieldNumber = 25;

	private static readonly uint HighestSoloRiftCompletedDefaultValue = 0u;

	private uint highestSoloRiftCompleted_;

	public const int DeprecatedAltLevelFieldNumber = 20;

	private static readonly int DeprecatedAltLevelDefaultValue = 0;

	private int deprecatedAltLevel_;

	public const int PvpRankFieldNumber = 21;

	private static readonly int PvpRankDefaultValue = 0;

	private int pvpRank_;

	public const int SeasonCreatedFieldNumber = 22;

	private static readonly uint SeasonCreatedDefaultValue = 0u;

	private uint seasonCreated_;

	public const int LastPlayedModeDeprecatedFieldNumber = 23;

	private static readonly uint LastPlayedModeDeprecatedDefaultValue = 0u;

	private uint lastPlayedModeDeprecated_;

	public const int OriginalHeroIdFieldNumber = 24;

	private EntityId originalHeroId_;

	public const int PlayerFlags2FieldNumber = 26;

	private static readonly uint PlayerFlags2DefaultValue = 0u;

	private uint playerFlags2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Digest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Version
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return version_;
			}
			return VersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersion => (_hasBits0 & 1) != 0;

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
			if ((_hasBits0 & 2) != 0)
			{
				return gbidClass_;
			}
			return GbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidClass => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return level_;
			}
			return LevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLevel => (_hasBits0 & 4) != 0;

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
	public RepeatedField<QuestHistoryEntry> QuestHistory => questHistory_;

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
	public int HighestUnlockedAct
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return highestUnlockedAct_;
			}
			return HighestUnlockedActDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			highestUnlockedAct_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestUnlockedAct => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return lastPlayedDifficultyDeprecated_;
			}
			return LastPlayedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			lastPlayedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedDifficultyDeprecated => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestUnlockedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return highestUnlockedDifficultyDeprecated_;
			}
			return HighestUnlockedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			highestUnlockedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestUnlockedDifficultyDeprecated => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedQuest
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return lastPlayedQuest_;
			}
			return LastPlayedQuestDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			lastPlayedQuest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedQuest => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedQuestStep
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return lastPlayedQuestStep_;
			}
			return LastPlayedQuestStepDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			lastPlayedQuestStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedQuestStep => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TimePlayed
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return timePlayed_;
			}
			return TimePlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			timePlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimePlayed => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestCompletedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x800) != 0)
			{
				return highestCompletedDifficultyDeprecated_;
			}
			return HighestCompletedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			highestCompletedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestCompletedDifficultyDeprecated => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			if ((_hasBits0 & 0x1000) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastPlayedTime
	{
		get
		{
			if ((_hasBits0 & 0x2000) != 0)
			{
				return lastPlayedTime_;
			}
			return LastPlayedTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			lastPlayedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedTime => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeleteTime
	{
		get
		{
			if ((_hasBits0 & 0x4000) != 0)
			{
				return deleteTime_;
			}
			return DeleteTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			deleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeleteTime => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestSoloRiftCompleted
	{
		get
		{
			if ((_hasBits0 & 0x80000) != 0)
			{
				return highestSoloRiftCompleted_;
			}
			return HighestSoloRiftCompletedDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			highestSoloRiftCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestSoloRiftCompleted => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeprecatedAltLevel
	{
		get
		{
			if ((_hasBits0 & 0x8000) != 0)
			{
				return deprecatedAltLevel_;
			}
			return DeprecatedAltLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			deprecatedAltLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedAltLevel => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PvpRank
	{
		get
		{
			if ((_hasBits0 & 0x10000) != 0)
			{
				return pvpRank_;
			}
			return PvpRankDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			pvpRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpRank => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonCreated
	{
		get
		{
			if ((_hasBits0 & 0x20000) != 0)
			{
				return seasonCreated_;
			}
			return SeasonCreatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			seasonCreated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonCreated => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastPlayedModeDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x40000) != 0)
			{
				return lastPlayedModeDeprecated_;
			}
			return LastPlayedModeDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			lastPlayedModeDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedModeDeprecated => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId OriginalHeroId
	{
		get
		{
			return originalHeroId_;
		}
		set
		{
			originalHeroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PlayerFlags2
	{
		get
		{
			if ((_hasBits0 & 0x100000) != 0)
			{
				return playerFlags2_;
			}
			return PlayerFlags2DefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			playerFlags2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayerFlags2 => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest(Digest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		version_ = other.version_;
		heroId_ = ((other.heroId_ != null) ? other.heroId_.Clone() : null);
		heroName_ = other.heroName_;
		gbidClass_ = other.gbidClass_;
		level_ = other.level_;
		playerFlags_ = other.playerFlags_;
		visualEquipment_ = ((other.visualEquipment_ != null) ? other.visualEquipment_.Clone() : null);
		questHistory_ = other.questHistory_.Clone();
		lastPlayedAct_ = other.lastPlayedAct_;
		highestUnlockedAct_ = other.highestUnlockedAct_;
		lastPlayedDifficultyDeprecated_ = other.lastPlayedDifficultyDeprecated_;
		highestUnlockedDifficultyDeprecated_ = other.highestUnlockedDifficultyDeprecated_;
		lastPlayedQuest_ = other.lastPlayedQuest_;
		lastPlayedQuestStep_ = other.lastPlayedQuestStep_;
		timePlayed_ = other.timePlayed_;
		highestCompletedDifficultyDeprecated_ = other.highestCompletedDifficultyDeprecated_;
		createTime_ = other.createTime_;
		lastPlayedTime_ = other.lastPlayedTime_;
		deleteTime_ = other.deleteTime_;
		highestSoloRiftCompleted_ = other.highestSoloRiftCompleted_;
		deprecatedAltLevel_ = other.deprecatedAltLevel_;
		pvpRank_ = other.pvpRank_;
		seasonCreated_ = other.seasonCreated_;
		lastPlayedModeDeprecated_ = other.lastPlayedModeDeprecated_;
		originalHeroId_ = ((other.originalHeroId_ != null) ? other.originalHeroId_.Clone() : null);
		playerFlags2_ = other.playerFlags2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest Clone()
	{
		return new Digest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -2;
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
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLevel()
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
	public void ClearHighestUnlockedAct()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedDifficultyDeprecated()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestUnlockedDifficultyDeprecated()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedQuest()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedQuestStep()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimePlayed()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestCompletedDifficultyDeprecated()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedTime()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeleteTime()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestSoloRiftCompleted()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedAltLevel()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpRank()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonCreated()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedModeDeprecated()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayerFlags2()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Digest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Digest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Version != other.Version)
		{
			return false;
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
		if (PlayerFlags != other.PlayerFlags)
		{
			return false;
		}
		if (!object.Equals(VisualEquipment, other.VisualEquipment))
		{
			return false;
		}
		if (!questHistory_.Equals(other.questHistory_))
		{
			return false;
		}
		if (LastPlayedAct != other.LastPlayedAct)
		{
			return false;
		}
		if (HighestUnlockedAct != other.HighestUnlockedAct)
		{
			return false;
		}
		if (LastPlayedDifficultyDeprecated != other.LastPlayedDifficultyDeprecated)
		{
			return false;
		}
		if (HighestUnlockedDifficultyDeprecated != other.HighestUnlockedDifficultyDeprecated)
		{
			return false;
		}
		if (LastPlayedQuest != other.LastPlayedQuest)
		{
			return false;
		}
		if (LastPlayedQuestStep != other.LastPlayedQuestStep)
		{
			return false;
		}
		if (TimePlayed != other.TimePlayed)
		{
			return false;
		}
		if (HighestCompletedDifficultyDeprecated != other.HighestCompletedDifficultyDeprecated)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (LastPlayedTime != other.LastPlayedTime)
		{
			return false;
		}
		if (DeleteTime != other.DeleteTime)
		{
			return false;
		}
		if (HighestSoloRiftCompleted != other.HighestSoloRiftCompleted)
		{
			return false;
		}
		if (DeprecatedAltLevel != other.DeprecatedAltLevel)
		{
			return false;
		}
		if (PvpRank != other.PvpRank)
		{
			return false;
		}
		if (SeasonCreated != other.SeasonCreated)
		{
			return false;
		}
		if (LastPlayedModeDeprecated != other.LastPlayedModeDeprecated)
		{
			return false;
		}
		if (!object.Equals(OriginalHeroId, other.OriginalHeroId))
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
		if (HasVersion)
		{
			num ^= Version.GetHashCode();
		}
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
		if (HasPlayerFlags)
		{
			num ^= PlayerFlags.GetHashCode();
		}
		if (visualEquipment_ != null)
		{
			num ^= VisualEquipment.GetHashCode();
		}
		num ^= questHistory_.GetHashCode();
		if (HasLastPlayedAct)
		{
			num ^= LastPlayedAct.GetHashCode();
		}
		if (HasHighestUnlockedAct)
		{
			num ^= HighestUnlockedAct.GetHashCode();
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			num ^= LastPlayedDifficultyDeprecated.GetHashCode();
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			num ^= HighestUnlockedDifficultyDeprecated.GetHashCode();
		}
		if (HasLastPlayedQuest)
		{
			num ^= LastPlayedQuest.GetHashCode();
		}
		if (HasLastPlayedQuestStep)
		{
			num ^= LastPlayedQuestStep.GetHashCode();
		}
		if (HasTimePlayed)
		{
			num ^= TimePlayed.GetHashCode();
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			num ^= HighestCompletedDifficultyDeprecated.GetHashCode();
		}
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasLastPlayedTime)
		{
			num ^= LastPlayedTime.GetHashCode();
		}
		if (HasDeleteTime)
		{
			num ^= DeleteTime.GetHashCode();
		}
		if (HasHighestSoloRiftCompleted)
		{
			num ^= HighestSoloRiftCompleted.GetHashCode();
		}
		if (HasDeprecatedAltLevel)
		{
			num ^= DeprecatedAltLevel.GetHashCode();
		}
		if (HasPvpRank)
		{
			num ^= PvpRank.GetHashCode();
		}
		if (HasSeasonCreated)
		{
			num ^= SeasonCreated.GetHashCode();
		}
		if (HasLastPlayedModeDeprecated)
		{
			num ^= LastPlayedModeDeprecated.GetHashCode();
		}
		if (originalHeroId_ != null)
		{
			num ^= OriginalHeroId.GetHashCode();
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
		if (HasVersion)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Version);
		}
		if (heroId_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(HeroId);
		}
		if (HasHeroName)
		{
			output.WriteRawTag(26);
			output.WriteString(HeroName);
		}
		if (HasGbidClass)
		{
			output.WriteRawTag(37);
			output.WriteSFixed32(GbidClass);
		}
		if (HasLevel)
		{
			output.WriteRawTag(40);
			output.WriteSInt32(Level);
		}
		if (HasPlayerFlags)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(PlayerFlags);
		}
		if (visualEquipment_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(VisualEquipment);
		}
		questHistory_.WriteTo(ref output, _repeated_questHistory_codec);
		if (HasLastPlayedAct)
		{
			output.WriteRawTag(72);
			output.WriteSInt32(LastPlayedAct);
		}
		if (HasHighestUnlockedAct)
		{
			output.WriteRawTag(80);
			output.WriteSInt32(HighestUnlockedAct);
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			output.WriteRawTag(88);
			output.WriteSInt32(LastPlayedDifficultyDeprecated);
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			output.WriteRawTag(96);
			output.WriteSInt32(HighestUnlockedDifficultyDeprecated);
		}
		if (HasLastPlayedQuest)
		{
			output.WriteRawTag(109);
			output.WriteSFixed32(LastPlayedQuest);
		}
		if (HasLastPlayedQuestStep)
		{
			output.WriteRawTag(112);
			output.WriteSInt32(LastPlayedQuestStep);
		}
		if (HasTimePlayed)
		{
			output.WriteRawTag(120);
			output.WriteUInt32(TimePlayed);
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			output.WriteRawTag(128, 1);
			output.WriteSInt32(HighestCompletedDifficultyDeprecated);
		}
		if (HasCreateTime)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt32(CreateTime);
		}
		if (HasLastPlayedTime)
		{
			output.WriteRawTag(144, 1);
			output.WriteUInt32(LastPlayedTime);
		}
		if (HasDeleteTime)
		{
			output.WriteRawTag(152, 1);
			output.WriteUInt32(DeleteTime);
		}
		if (HasDeprecatedAltLevel)
		{
			output.WriteRawTag(160, 1);
			output.WriteSInt32(DeprecatedAltLevel);
		}
		if (HasPvpRank)
		{
			output.WriteRawTag(168, 1);
			output.WriteSInt32(PvpRank);
		}
		if (HasSeasonCreated)
		{
			output.WriteRawTag(176, 1);
			output.WriteUInt32(SeasonCreated);
		}
		if (HasLastPlayedModeDeprecated)
		{
			output.WriteRawTag(184, 1);
			output.WriteUInt32(LastPlayedModeDeprecated);
		}
		if (originalHeroId_ != null)
		{
			output.WriteRawTag(194, 1);
			output.WriteMessage(OriginalHeroId);
		}
		if (HasHighestSoloRiftCompleted)
		{
			output.WriteRawTag(200, 1);
			output.WriteUInt32(HighestSoloRiftCompleted);
		}
		if (HasPlayerFlags2)
		{
			output.WriteRawTag(208, 1);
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
		if (HasVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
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
		if (HasPlayerFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayerFlags);
		}
		if (visualEquipment_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(VisualEquipment);
		}
		num += questHistory_.CalculateSize(_repeated_questHistory_codec);
		if (HasLastPlayedAct)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedAct);
		}
		if (HasHighestUnlockedAct)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HighestUnlockedAct);
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedDifficultyDeprecated);
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HighestUnlockedDifficultyDeprecated);
		}
		if (HasLastPlayedQuest)
		{
			num += 5;
		}
		if (HasLastPlayedQuestStep)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedQuestStep);
		}
		if (HasTimePlayed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TimePlayed);
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(HighestCompletedDifficultyDeprecated);
		}
		if (HasCreateTime)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (HasLastPlayedTime)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LastPlayedTime);
		}
		if (HasDeleteTime)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DeleteTime);
		}
		if (HasHighestSoloRiftCompleted)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HighestSoloRiftCompleted);
		}
		if (HasDeprecatedAltLevel)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(DeprecatedAltLevel);
		}
		if (HasPvpRank)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(PvpRank);
		}
		if (HasSeasonCreated)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(SeasonCreated);
		}
		if (HasLastPlayedModeDeprecated)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LastPlayedModeDeprecated);
		}
		if (originalHeroId_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OriginalHeroId);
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
	public void MergeFrom(Digest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasVersion)
		{
			Version = other.Version;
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
		if (other.HasPlayerFlags)
		{
			PlayerFlags = other.PlayerFlags;
		}
		if (other.visualEquipment_ != null)
		{
			if (visualEquipment_ == null)
			{
				VisualEquipment = new VisualEquipment();
			}
			VisualEquipment.MergeFrom(other.VisualEquipment);
		}
		questHistory_.Add(other.questHistory_);
		if (other.HasLastPlayedAct)
		{
			LastPlayedAct = other.LastPlayedAct;
		}
		if (other.HasHighestUnlockedAct)
		{
			HighestUnlockedAct = other.HighestUnlockedAct;
		}
		if (other.HasLastPlayedDifficultyDeprecated)
		{
			LastPlayedDifficultyDeprecated = other.LastPlayedDifficultyDeprecated;
		}
		if (other.HasHighestUnlockedDifficultyDeprecated)
		{
			HighestUnlockedDifficultyDeprecated = other.HighestUnlockedDifficultyDeprecated;
		}
		if (other.HasLastPlayedQuest)
		{
			LastPlayedQuest = other.LastPlayedQuest;
		}
		if (other.HasLastPlayedQuestStep)
		{
			LastPlayedQuestStep = other.LastPlayedQuestStep;
		}
		if (other.HasTimePlayed)
		{
			TimePlayed = other.TimePlayed;
		}
		if (other.HasHighestCompletedDifficultyDeprecated)
		{
			HighestCompletedDifficultyDeprecated = other.HighestCompletedDifficultyDeprecated;
		}
		if (other.HasCreateTime)
		{
			CreateTime = other.CreateTime;
		}
		if (other.HasLastPlayedTime)
		{
			LastPlayedTime = other.LastPlayedTime;
		}
		if (other.HasDeleteTime)
		{
			DeleteTime = other.DeleteTime;
		}
		if (other.HasHighestSoloRiftCompleted)
		{
			HighestSoloRiftCompleted = other.HighestSoloRiftCompleted;
		}
		if (other.HasDeprecatedAltLevel)
		{
			DeprecatedAltLevel = other.DeprecatedAltLevel;
		}
		if (other.HasPvpRank)
		{
			PvpRank = other.PvpRank;
		}
		if (other.HasSeasonCreated)
		{
			SeasonCreated = other.SeasonCreated;
		}
		if (other.HasLastPlayedModeDeprecated)
		{
			LastPlayedModeDeprecated = other.LastPlayedModeDeprecated;
		}
		if (other.originalHeroId_ != null)
		{
			if (originalHeroId_ == null)
			{
				OriginalHeroId = new EntityId();
			}
			OriginalHeroId.MergeFrom(other.OriginalHeroId);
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
			case 8u:
				Version = input.ReadUInt32();
				break;
			case 18u:
				if (heroId_ == null)
				{
					HeroId = new EntityId();
				}
				input.ReadMessage(HeroId);
				break;
			case 26u:
				HeroName = input.ReadString();
				break;
			case 37u:
				GbidClass = input.ReadSFixed32();
				break;
			case 40u:
				Level = input.ReadSInt32();
				break;
			case 48u:
				PlayerFlags = input.ReadUInt32();
				break;
			case 58u:
				if (visualEquipment_ == null)
				{
					VisualEquipment = new VisualEquipment();
				}
				input.ReadMessage(VisualEquipment);
				break;
			case 66u:
				questHistory_.AddEntriesFrom(ref input, _repeated_questHistory_codec);
				break;
			case 72u:
				LastPlayedAct = input.ReadSInt32();
				break;
			case 80u:
				HighestUnlockedAct = input.ReadSInt32();
				break;
			case 88u:
				LastPlayedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 96u:
				HighestUnlockedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 109u:
				LastPlayedQuest = input.ReadSFixed32();
				break;
			case 112u:
				LastPlayedQuestStep = input.ReadSInt32();
				break;
			case 120u:
				TimePlayed = input.ReadUInt32();
				break;
			case 128u:
				HighestCompletedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 136u:
				CreateTime = input.ReadUInt32();
				break;
			case 144u:
				LastPlayedTime = input.ReadUInt32();
				break;
			case 152u:
				DeleteTime = input.ReadUInt32();
				break;
			case 160u:
				DeprecatedAltLevel = input.ReadSInt32();
				break;
			case 168u:
				PvpRank = input.ReadSInt32();
				break;
			case 176u:
				SeasonCreated = input.ReadUInt32();
				break;
			case 184u:
				LastPlayedModeDeprecated = input.ReadUInt32();
				break;
			case 194u:
				if (originalHeroId_ == null)
				{
					OriginalHeroId = new EntityId();
				}
				input.ReadMessage(OriginalHeroId);
				break;
			case 200u:
				HighestSoloRiftCompleted = input.ReadUInt32();
				break;
			case 208u:
				PlayerFlags2 = input.ReadUInt32();
				break;
			}
		}
	}
}
