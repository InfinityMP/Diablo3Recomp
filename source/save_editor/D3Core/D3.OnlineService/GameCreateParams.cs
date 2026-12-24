using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GameCreateParams : IMessage<GameCreateParams>, IMessage, IEquatable<GameCreateParams>, IDeepCloneable<GameCreateParams>, IBufferMessage
{
	private static readonly MessageParser<GameCreateParams> _parser = new MessageParser<GameCreateParams>(() => new GameCreateParams());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GameTypeFieldNumber = 1;

	private static readonly int GameTypeDefaultValue = 0;

	private int gameType_;

	public const int CreationFlagsFieldNumber = 2;

	private static readonly uint CreationFlagsDefaultValue = 0u;

	private uint creationFlags_;

	public const int CampaignOrAdventureModeFieldNumber = 3;

	private CampaignOrAdventureModeCreateParams campaignOrAdventureMode_;

	public const int PvpFieldNumber = 4;

	private PvPCreateParams pvp_;

	public const int NameFieldNumber = 5;

	private static readonly string NameDefaultValue = "";

	private string name_;

	public const int OpenToFriendsFieldNumber = 6;

	private static readonly bool OpenToFriendsDefaultValue = false;

	private bool openToFriends_;

	public const int ChallengeFieldNumber = 7;

	private ChallengeCreateParams challenge_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GameCreateParams> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[9];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameType
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gameType_;
			}
			return GameTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gameType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreationFlags
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return creationFlags_;
			}
			return CreationFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			creationFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreationFlags => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CampaignOrAdventureModeCreateParams CampaignOrAdventureMode
	{
		get
		{
			return campaignOrAdventureMode_;
		}
		set
		{
			campaignOrAdventureMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvPCreateParams Pvp
	{
		get
		{
			return pvp_;
		}
		set
		{
			pvp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_ ?? NameDefaultValue;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => name_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OpenToFriends
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return openToFriends_;
			}
			return OpenToFriendsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			openToFriends_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOpenToFriends => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChallengeCreateParams Challenge
	{
		get
		{
			return challenge_;
		}
		set
		{
			challenge_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCreateParams()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCreateParams(GameCreateParams other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gameType_ = other.gameType_;
		creationFlags_ = other.creationFlags_;
		campaignOrAdventureMode_ = ((other.campaignOrAdventureMode_ != null) ? other.campaignOrAdventureMode_.Clone() : null);
		pvp_ = ((other.pvp_ != null) ? other.pvp_.Clone() : null);
		name_ = other.name_;
		openToFriends_ = other.openToFriends_;
		challenge_ = ((other.challenge_ != null) ? other.challenge_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameCreateParams Clone()
	{
		return new GameCreateParams(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreationFlags()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOpenToFriends()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameCreateParams);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameCreateParams other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GameType != other.GameType)
		{
			return false;
		}
		if (CreationFlags != other.CreationFlags)
		{
			return false;
		}
		if (!object.Equals(CampaignOrAdventureMode, other.CampaignOrAdventureMode))
		{
			return false;
		}
		if (!object.Equals(Pvp, other.Pvp))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (OpenToFriends != other.OpenToFriends)
		{
			return false;
		}
		if (!object.Equals(Challenge, other.Challenge))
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
		if (HasGameType)
		{
			num ^= GameType.GetHashCode();
		}
		if (HasCreationFlags)
		{
			num ^= CreationFlags.GetHashCode();
		}
		if (campaignOrAdventureMode_ != null)
		{
			num ^= CampaignOrAdventureMode.GetHashCode();
		}
		if (pvp_ != null)
		{
			num ^= Pvp.GetHashCode();
		}
		if (HasName)
		{
			num ^= Name.GetHashCode();
		}
		if (HasOpenToFriends)
		{
			num ^= OpenToFriends.GetHashCode();
		}
		if (challenge_ != null)
		{
			num ^= Challenge.GetHashCode();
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
		if (HasGameType)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(GameType);
		}
		if (HasCreationFlags)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(CreationFlags);
		}
		if (campaignOrAdventureMode_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(CampaignOrAdventureMode);
		}
		if (pvp_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Pvp);
		}
		if (HasName)
		{
			output.WriteRawTag(42);
			output.WriteString(Name);
		}
		if (HasOpenToFriends)
		{
			output.WriteRawTag(48);
			output.WriteBool(OpenToFriends);
		}
		if (challenge_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(Challenge);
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
		if (HasGameType)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(GameType);
		}
		if (HasCreationFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreationFlags);
		}
		if (campaignOrAdventureMode_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CampaignOrAdventureMode);
		}
		if (pvp_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pvp);
		}
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasOpenToFriends)
		{
			num += 2;
		}
		if (challenge_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Challenge);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameCreateParams other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasGameType)
		{
			GameType = other.GameType;
		}
		if (other.HasCreationFlags)
		{
			CreationFlags = other.CreationFlags;
		}
		if (other.campaignOrAdventureMode_ != null)
		{
			if (campaignOrAdventureMode_ == null)
			{
				CampaignOrAdventureMode = new CampaignOrAdventureModeCreateParams();
			}
			CampaignOrAdventureMode.MergeFrom(other.CampaignOrAdventureMode);
		}
		if (other.pvp_ != null)
		{
			if (pvp_ == null)
			{
				Pvp = new PvPCreateParams();
			}
			Pvp.MergeFrom(other.Pvp);
		}
		if (other.HasName)
		{
			Name = other.Name;
		}
		if (other.HasOpenToFriends)
		{
			OpenToFriends = other.OpenToFriends;
		}
		if (other.challenge_ != null)
		{
			if (challenge_ == null)
			{
				Challenge = new ChallengeCreateParams();
			}
			Challenge.MergeFrom(other.Challenge);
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
				GameType = input.ReadSInt32();
				break;
			case 16u:
				CreationFlags = input.ReadUInt32();
				break;
			case 26u:
				if (campaignOrAdventureMode_ == null)
				{
					CampaignOrAdventureMode = new CampaignOrAdventureModeCreateParams();
				}
				input.ReadMessage(CampaignOrAdventureMode);
				break;
			case 34u:
				if (pvp_ == null)
				{
					Pvp = new PvPCreateParams();
				}
				input.ReadMessage(Pvp);
				break;
			case 42u:
				Name = input.ReadString();
				break;
			case 48u:
				OpenToFriends = input.ReadBool();
				break;
			case 58u:
				if (challenge_ == null)
				{
					Challenge = new ChallengeCreateParams();
				}
				input.ReadMessage(Challenge);
				break;
			}
		}
	}
}
