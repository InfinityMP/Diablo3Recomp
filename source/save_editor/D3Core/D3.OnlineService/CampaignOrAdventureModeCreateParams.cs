using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CampaignOrAdventureModeCreateParams : IMessage<CampaignOrAdventureModeCreateParams>, IMessage, IEquatable<CampaignOrAdventureModeCreateParams>, IDeepCloneable<CampaignOrAdventureModeCreateParams>, IBufferMessage
{
	private static readonly MessageParser<CampaignOrAdventureModeCreateParams> _parser = new MessageParser<CampaignOrAdventureModeCreateParams>(() => new CampaignOrAdventureModeCreateParams());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ActFieldNumber = 1;

	private static readonly int ActDefaultValue = 0;

	private int act_;

	public const int SnoQuestFieldNumber = 2;

	private static readonly int SnoQuestDefaultValue = -1;

	private int snoQuest_;

	public const int QuestStepIdFieldNumber = 3;

	private static readonly int QuestStepIdDefaultValue = -1;

	private int questStepId_;

	public const int ResumeFromSaveHeroIdFieldNumber = 4;

	private EntityId resumeFromSaveHeroId_;

	public const int DeprecatedOpenToFriendsFieldNumber = 5;

	private static readonly bool DeprecatedOpenToFriendsDefaultValue = false;

	private bool deprecatedOpenToFriends_;

	public const int DeprecatedOpenToFriendsMessageFieldNumber = 6;

	private static readonly string DeprecatedOpenToFriendsMessageDefaultValue = "";

	private string deprecatedOpenToFriendsMessage_;

	public const int HandicapLevelFieldNumber = 7;

	private static readonly int HandicapLevelDefaultValue = 0;

	private int handicapLevel_;

	public const int GameTagFieldNumber = 8;

	private static readonly string GameTagDefaultValue = "";

	private string gameTag_;

	public const int MonsterLevelFieldNumber = 9;

	private static readonly int MonsterLevelDefaultValue = -1;

	private int monsterLevel_;

	public const int DeprecatedWeeklyChallengeOverrideFieldNumber = 10;

	private static readonly int DeprecatedWeeklyChallengeOverrideDefaultValue = 0;

	private int deprecatedWeeklyChallengeOverride_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CampaignOrAdventureModeCreateParams> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Act
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return act_;
			}
			return ActDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			act_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAct => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoQuest
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return snoQuest_;
			}
			return SnoQuestDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			snoQuest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoQuest => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestStepId
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return questStepId_;
			}
			return QuestStepIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			questStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuestStepId => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId ResumeFromSaveHeroId
	{
		get
		{
			return resumeFromSaveHeroId_;
		}
		set
		{
			resumeFromSaveHeroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeprecatedOpenToFriends
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return deprecatedOpenToFriends_;
			}
			return DeprecatedOpenToFriendsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			deprecatedOpenToFriends_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedOpenToFriends => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeprecatedOpenToFriendsMessage
	{
		get
		{
			return deprecatedOpenToFriendsMessage_ ?? DeprecatedOpenToFriendsMessageDefaultValue;
		}
		set
		{
			deprecatedOpenToFriendsMessage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedOpenToFriendsMessage => deprecatedOpenToFriendsMessage_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandicapLevel
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return handicapLevel_;
			}
			return HandicapLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			handicapLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHandicapLevel => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GameTag
	{
		get
		{
			return gameTag_ ?? GameTagDefaultValue;
		}
		set
		{
			gameTag_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameTag => gameTag_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterLevel
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return monsterLevel_;
			}
			return MonsterLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			monsterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMonsterLevel => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeprecatedWeeklyChallengeOverride
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return deprecatedWeeklyChallengeOverride_;
			}
			return DeprecatedWeeklyChallengeOverrideDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			deprecatedWeeklyChallengeOverride_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedWeeklyChallengeOverride => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CampaignOrAdventureModeCreateParams()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CampaignOrAdventureModeCreateParams(CampaignOrAdventureModeCreateParams other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		act_ = other.act_;
		snoQuest_ = other.snoQuest_;
		questStepId_ = other.questStepId_;
		resumeFromSaveHeroId_ = ((other.resumeFromSaveHeroId_ != null) ? other.resumeFromSaveHeroId_.Clone() : null);
		deprecatedOpenToFriends_ = other.deprecatedOpenToFriends_;
		deprecatedOpenToFriendsMessage_ = other.deprecatedOpenToFriendsMessage_;
		handicapLevel_ = other.handicapLevel_;
		gameTag_ = other.gameTag_;
		monsterLevel_ = other.monsterLevel_;
		deprecatedWeeklyChallengeOverride_ = other.deprecatedWeeklyChallengeOverride_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CampaignOrAdventureModeCreateParams Clone()
	{
		return new CampaignOrAdventureModeCreateParams(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAct()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoQuest()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuestStepId()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedOpenToFriends()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedOpenToFriendsMessage()
	{
		deprecatedOpenToFriendsMessage_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHandicapLevel()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameTag()
	{
		gameTag_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMonsterLevel()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedWeeklyChallengeOverride()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CampaignOrAdventureModeCreateParams);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CampaignOrAdventureModeCreateParams other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Act != other.Act)
		{
			return false;
		}
		if (SnoQuest != other.SnoQuest)
		{
			return false;
		}
		if (QuestStepId != other.QuestStepId)
		{
			return false;
		}
		if (!object.Equals(ResumeFromSaveHeroId, other.ResumeFromSaveHeroId))
		{
			return false;
		}
		if (DeprecatedOpenToFriends != other.DeprecatedOpenToFriends)
		{
			return false;
		}
		if (DeprecatedOpenToFriendsMessage != other.DeprecatedOpenToFriendsMessage)
		{
			return false;
		}
		if (HandicapLevel != other.HandicapLevel)
		{
			return false;
		}
		if (GameTag != other.GameTag)
		{
			return false;
		}
		if (MonsterLevel != other.MonsterLevel)
		{
			return false;
		}
		if (DeprecatedWeeklyChallengeOverride != other.DeprecatedWeeklyChallengeOverride)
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
		if (HasAct)
		{
			num ^= Act.GetHashCode();
		}
		if (HasSnoQuest)
		{
			num ^= SnoQuest.GetHashCode();
		}
		if (HasQuestStepId)
		{
			num ^= QuestStepId.GetHashCode();
		}
		if (resumeFromSaveHeroId_ != null)
		{
			num ^= ResumeFromSaveHeroId.GetHashCode();
		}
		if (HasDeprecatedOpenToFriends)
		{
			num ^= DeprecatedOpenToFriends.GetHashCode();
		}
		if (HasDeprecatedOpenToFriendsMessage)
		{
			num ^= DeprecatedOpenToFriendsMessage.GetHashCode();
		}
		if (HasHandicapLevel)
		{
			num ^= HandicapLevel.GetHashCode();
		}
		if (HasGameTag)
		{
			num ^= GameTag.GetHashCode();
		}
		if (HasMonsterLevel)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (HasDeprecatedWeeklyChallengeOverride)
		{
			num ^= DeprecatedWeeklyChallengeOverride.GetHashCode();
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
		if (HasAct)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(Act);
		}
		if (HasSnoQuest)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(SnoQuest);
		}
		if (HasQuestStepId)
		{
			output.WriteRawTag(24);
			output.WriteInt32(QuestStepId);
		}
		if (resumeFromSaveHeroId_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(ResumeFromSaveHeroId);
		}
		if (HasDeprecatedOpenToFriends)
		{
			output.WriteRawTag(40);
			output.WriteBool(DeprecatedOpenToFriends);
		}
		if (HasDeprecatedOpenToFriendsMessage)
		{
			output.WriteRawTag(50);
			output.WriteString(DeprecatedOpenToFriendsMessage);
		}
		if (HasHandicapLevel)
		{
			output.WriteRawTag(56);
			output.WriteInt32(HandicapLevel);
		}
		if (HasGameTag)
		{
			output.WriteRawTag(66);
			output.WriteString(GameTag);
		}
		if (HasMonsterLevel)
		{
			output.WriteRawTag(72);
			output.WriteInt32(MonsterLevel);
		}
		if (HasDeprecatedWeeklyChallengeOverride)
		{
			output.WriteRawTag(80);
			output.WriteInt32(DeprecatedWeeklyChallengeOverride);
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
		if (HasAct)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(Act);
		}
		if (HasSnoQuest)
		{
			num += 5;
		}
		if (HasQuestStepId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestStepId);
		}
		if (resumeFromSaveHeroId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResumeFromSaveHeroId);
		}
		if (HasDeprecatedOpenToFriends)
		{
			num += 2;
		}
		if (HasDeprecatedOpenToFriendsMessage)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeprecatedOpenToFriendsMessage);
		}
		if (HasHandicapLevel)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandicapLevel);
		}
		if (HasGameTag)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GameTag);
		}
		if (HasMonsterLevel)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (HasDeprecatedWeeklyChallengeOverride)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeprecatedWeeklyChallengeOverride);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CampaignOrAdventureModeCreateParams other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasAct)
		{
			Act = other.Act;
		}
		if (other.HasSnoQuest)
		{
			SnoQuest = other.SnoQuest;
		}
		if (other.HasQuestStepId)
		{
			QuestStepId = other.QuestStepId;
		}
		if (other.resumeFromSaveHeroId_ != null)
		{
			if (resumeFromSaveHeroId_ == null)
			{
				ResumeFromSaveHeroId = new EntityId();
			}
			ResumeFromSaveHeroId.MergeFrom(other.ResumeFromSaveHeroId);
		}
		if (other.HasDeprecatedOpenToFriends)
		{
			DeprecatedOpenToFriends = other.DeprecatedOpenToFriends;
		}
		if (other.HasDeprecatedOpenToFriendsMessage)
		{
			DeprecatedOpenToFriendsMessage = other.DeprecatedOpenToFriendsMessage;
		}
		if (other.HasHandicapLevel)
		{
			HandicapLevel = other.HandicapLevel;
		}
		if (other.HasGameTag)
		{
			GameTag = other.GameTag;
		}
		if (other.HasMonsterLevel)
		{
			MonsterLevel = other.MonsterLevel;
		}
		if (other.HasDeprecatedWeeklyChallengeOverride)
		{
			DeprecatedWeeklyChallengeOverride = other.DeprecatedWeeklyChallengeOverride;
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
				Act = input.ReadSInt32();
				break;
			case 21u:
				SnoQuest = input.ReadSFixed32();
				break;
			case 24u:
				QuestStepId = input.ReadInt32();
				break;
			case 34u:
				if (resumeFromSaveHeroId_ == null)
				{
					ResumeFromSaveHeroId = new EntityId();
				}
				input.ReadMessage(ResumeFromSaveHeroId);
				break;
			case 40u:
				DeprecatedOpenToFriends = input.ReadBool();
				break;
			case 50u:
				DeprecatedOpenToFriendsMessage = input.ReadString();
				break;
			case 56u:
				HandicapLevel = input.ReadInt32();
				break;
			case 66u:
				GameTag = input.ReadString();
				break;
			case 72u:
				MonsterLevel = input.ReadInt32();
				break;
			case 80u:
				DeprecatedWeeklyChallengeOverride = input.ReadInt32();
				break;
			}
		}
	}
}
