using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PvpTeam : IMessage<PvpTeam>, IMessage, IEquatable<PvpTeam>, IDeepCloneable<PvpTeam>, IBufferMessage
{
	private static readonly MessageParser<PvpTeam> _parser = new MessageParser<PvpTeam>(() => new PvpTeam());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TeamIdFieldNumber = 1;

	private static readonly ulong TeamIdDefaultValue = 0uL;

	private ulong teamId_;

	public const int RatingFieldNumber = 2;

	private static readonly float RatingDefaultValue = 0f;

	private float rating_;

	public const int RatingVarianceFieldNumber = 3;

	private static readonly float RatingVarianceDefaultValue = 0f;

	private float ratingVariance_;

	public const int BootstrapFieldNumber = 4;

	private static readonly float BootstrapDefaultValue = 0f;

	private float bootstrap_;

	public const int GamesPlayedFieldNumber = 5;

	private static readonly int GamesPlayedDefaultValue = 0;

	private int gamesPlayed_;

	public const int LastPlayedFieldNumber = 6;

	private static readonly uint LastPlayedDefaultValue = 0u;

	private uint lastPlayed_;

	public const int NumMembersFieldNumber = 7;

	private static readonly int NumMembersDefaultValue = 0;

	private int numMembers_;

	public const int GameModeFieldNumber = 8;

	private static readonly int GameModeDefaultValue = 0;

	private int gameMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PvpTeam> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[16];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong TeamId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return teamId_;
			}
			return TeamIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			teamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTeamId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rating
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return rating_;
			}
			return RatingDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			rating_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRating => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RatingVariance
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return ratingVariance_;
			}
			return RatingVarianceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			ratingVariance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRatingVariance => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Bootstrap
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return bootstrap_;
			}
			return BootstrapDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			bootstrap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBootstrap => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamesPlayed
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return gamesPlayed_;
			}
			return GamesPlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			gamesPlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGamesPlayed => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastPlayed
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return lastPlayed_;
			}
			return LastPlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			lastPlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayed => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumMembers
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return numMembers_;
			}
			return NumMembersDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			numMembers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumMembers => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameMode
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return gameMode_;
			}
			return GameModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			gameMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameMode => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpTeam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpTeam(PvpTeam other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		teamId_ = other.teamId_;
		rating_ = other.rating_;
		ratingVariance_ = other.ratingVariance_;
		bootstrap_ = other.bootstrap_;
		gamesPlayed_ = other.gamesPlayed_;
		lastPlayed_ = other.lastPlayed_;
		numMembers_ = other.numMembers_;
		gameMode_ = other.gameMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpTeam Clone()
	{
		return new PvpTeam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTeamId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRating()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRatingVariance()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBootstrap()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGamesPlayed()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayed()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumMembers()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameMode()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PvpTeam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PvpTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rating, other.Rating))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RatingVariance, other.RatingVariance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Bootstrap, other.Bootstrap))
		{
			return false;
		}
		if (GamesPlayed != other.GamesPlayed)
		{
			return false;
		}
		if (LastPlayed != other.LastPlayed)
		{
			return false;
		}
		if (NumMembers != other.NumMembers)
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
		if (HasTeamId)
		{
			num ^= TeamId.GetHashCode();
		}
		if (HasRating)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rating);
		}
		if (HasRatingVariance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RatingVariance);
		}
		if (HasBootstrap)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Bootstrap);
		}
		if (HasGamesPlayed)
		{
			num ^= GamesPlayed.GetHashCode();
		}
		if (HasLastPlayed)
		{
			num ^= LastPlayed.GetHashCode();
		}
		if (HasNumMembers)
		{
			num ^= NumMembers.GetHashCode();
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
		if (HasTeamId)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(TeamId);
		}
		if (HasRating)
		{
			output.WriteRawTag(21);
			output.WriteFloat(Rating);
		}
		if (HasRatingVariance)
		{
			output.WriteRawTag(29);
			output.WriteFloat(RatingVariance);
		}
		if (HasBootstrap)
		{
			output.WriteRawTag(37);
			output.WriteFloat(Bootstrap);
		}
		if (HasGamesPlayed)
		{
			output.WriteRawTag(40);
			output.WriteInt32(GamesPlayed);
		}
		if (HasLastPlayed)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(LastPlayed);
		}
		if (HasNumMembers)
		{
			output.WriteRawTag(56);
			output.WriteInt32(NumMembers);
		}
		if (HasGameMode)
		{
			output.WriteRawTag(64);
			output.WriteInt32(GameMode);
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
		if (HasTeamId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (HasRating)
		{
			num += 5;
		}
		if (HasRatingVariance)
		{
			num += 5;
		}
		if (HasBootstrap)
		{
			num += 5;
		}
		if (HasGamesPlayed)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamesPlayed);
		}
		if (HasLastPlayed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastPlayed);
		}
		if (HasNumMembers)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumMembers);
		}
		if (HasGameMode)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PvpTeam other)
	{
		if (other != null)
		{
			if (other.HasTeamId)
			{
				TeamId = other.TeamId;
			}
			if (other.HasRating)
			{
				Rating = other.Rating;
			}
			if (other.HasRatingVariance)
			{
				RatingVariance = other.RatingVariance;
			}
			if (other.HasBootstrap)
			{
				Bootstrap = other.Bootstrap;
			}
			if (other.HasGamesPlayed)
			{
				GamesPlayed = other.GamesPlayed;
			}
			if (other.HasLastPlayed)
			{
				LastPlayed = other.LastPlayed;
			}
			if (other.HasNumMembers)
			{
				NumMembers = other.NumMembers;
			}
			if (other.HasGameMode)
			{
				GameMode = other.GameMode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				TeamId = input.ReadUInt64();
				break;
			case 21u:
				Rating = input.ReadFloat();
				break;
			case 29u:
				RatingVariance = input.ReadFloat();
				break;
			case 37u:
				Bootstrap = input.ReadFloat();
				break;
			case 40u:
				GamesPlayed = input.ReadInt32();
				break;
			case 48u:
				LastPlayed = input.ReadUInt32();
				break;
			case 56u:
				NumMembers = input.ReadInt32();
				break;
			case 64u:
				GameMode = input.ReadInt32();
				break;
			}
		}
	}
}
