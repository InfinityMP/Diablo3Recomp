using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PvpMatch : IMessage<PvpMatch>, IMessage, IEquatable<PvpMatch>, IDeepCloneable<PvpMatch>, IBufferMessage
{
	private static readonly MessageParser<PvpMatch> _parser = new MessageParser<PvpMatch>(() => new PvpMatch());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ArenaFieldNumber = 1;

	private static readonly uint ArenaDefaultValue = 0u;

	private uint arena_;

	public const int PlayersFieldNumber = 2;

	private PvpMatchPlayers players_;

	public const int ScoreTeam0FieldNumber = 3;

	private static readonly uint ScoreTeam0DefaultValue = 0u;

	private uint scoreTeam0_;

	public const int ScoreTeam1FieldNumber = 4;

	private static readonly uint ScoreTeam1DefaultValue = 0u;

	private uint scoreTeam1_;

	public const int PlayTimeFieldNumber = 5;

	private static readonly uint PlayTimeDefaultValue = 0u;

	private uint playTime_;

	public const int HeroIdFieldNumber = 6;

	private static readonly uint HeroIdDefaultValue = 0u;

	private uint heroId_;

	public const int GameModeFieldNumber = 7;

	private static readonly uint GameModeDefaultValue = 0u;

	private uint gameMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PvpMatch> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[14];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Arena
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return arena_;
			}
			return ArenaDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			arena_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasArena => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayers Players
	{
		get
		{
			return players_;
		}
		set
		{
			players_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ScoreTeam0
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return scoreTeam0_;
			}
			return ScoreTeam0DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			scoreTeam0_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScoreTeam0 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ScoreTeam1
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return scoreTeam1_;
			}
			return ScoreTeam1DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			scoreTeam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScoreTeam1 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PlayTime
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return playTime_;
			}
			return PlayTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			playTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayTime => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HeroId
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return heroId_;
			}
			return HeroIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			heroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroId => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GameMode
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return gameMode_;
			}
			return GameModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			gameMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameMode => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatch()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatch(PvpMatch other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		arena_ = other.arena_;
		players_ = ((other.players_ != null) ? other.players_.Clone() : null);
		scoreTeam0_ = other.scoreTeam0_;
		scoreTeam1_ = other.scoreTeam1_;
		playTime_ = other.playTime_;
		heroId_ = other.heroId_;
		gameMode_ = other.gameMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatch Clone()
	{
		return new PvpMatch(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearArena()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScoreTeam0()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScoreTeam1()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayTime()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroId()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameMode()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PvpMatch);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PvpMatch other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Arena != other.Arena)
		{
			return false;
		}
		if (!object.Equals(Players, other.Players))
		{
			return false;
		}
		if (ScoreTeam0 != other.ScoreTeam0)
		{
			return false;
		}
		if (ScoreTeam1 != other.ScoreTeam1)
		{
			return false;
		}
		if (PlayTime != other.PlayTime)
		{
			return false;
		}
		if (HeroId != other.HeroId)
		{
			return false;
		}
		if (GameMode != other.GameMode)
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
		if (HasArena)
		{
			num ^= Arena.GetHashCode();
		}
		if (players_ != null)
		{
			num ^= Players.GetHashCode();
		}
		if (HasScoreTeam0)
		{
			num ^= ScoreTeam0.GetHashCode();
		}
		if (HasScoreTeam1)
		{
			num ^= ScoreTeam1.GetHashCode();
		}
		if (HasPlayTime)
		{
			num ^= PlayTime.GetHashCode();
		}
		if (HasHeroId)
		{
			num ^= HeroId.GetHashCode();
		}
		if (HasGameMode)
		{
			num ^= GameMode.GetHashCode();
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
		if (HasArena)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Arena);
		}
		if (players_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Players);
		}
		if (HasScoreTeam0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(ScoreTeam0);
		}
		if (HasScoreTeam1)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(ScoreTeam1);
		}
		if (HasPlayTime)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(PlayTime);
		}
		if (HasHeroId)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(HeroId);
		}
		if (HasGameMode)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(GameMode);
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
		if (HasArena)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Arena);
		}
		if (players_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Players);
		}
		if (HasScoreTeam0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ScoreTeam0);
		}
		if (HasScoreTeam1)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ScoreTeam1);
		}
		if (HasPlayTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayTime);
		}
		if (HasHeroId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HeroId);
		}
		if (HasGameMode)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GameMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PvpMatch other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasArena)
		{
			Arena = other.Arena;
		}
		if (other.players_ != null)
		{
			if (players_ == null)
			{
				Players = new PvpMatchPlayers();
			}
			Players.MergeFrom(other.Players);
		}
		if (other.HasScoreTeam0)
		{
			ScoreTeam0 = other.ScoreTeam0;
		}
		if (other.HasScoreTeam1)
		{
			ScoreTeam1 = other.ScoreTeam1;
		}
		if (other.HasPlayTime)
		{
			PlayTime = other.PlayTime;
		}
		if (other.HasHeroId)
		{
			HeroId = other.HeroId;
		}
		if (other.HasGameMode)
		{
			GameMode = other.GameMode;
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
				Arena = input.ReadUInt32();
				break;
			case 18u:
				if (players_ == null)
				{
					Players = new PvpMatchPlayers();
				}
				input.ReadMessage(Players);
				break;
			case 24u:
				ScoreTeam0 = input.ReadUInt32();
				break;
			case 32u:
				ScoreTeam1 = input.ReadUInt32();
				break;
			case 40u:
				PlayTime = input.ReadUInt32();
				break;
			case 48u:
				HeroId = input.ReadUInt32();
				break;
			case 56u:
				GameMode = input.ReadUInt32();
				break;
			}
		}
	}
}
