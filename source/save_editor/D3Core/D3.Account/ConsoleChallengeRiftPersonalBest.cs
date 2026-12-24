using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleChallengeRiftPersonalBest : IMessage<ConsoleChallengeRiftPersonalBest>, IMessage, IEquatable<ConsoleChallengeRiftPersonalBest>, IDeepCloneable<ConsoleChallengeRiftPersonalBest>, IBufferMessage
{
	private static readonly MessageParser<ConsoleChallengeRiftPersonalBest> _parser = new MessageParser<ConsoleChallengeRiftPersonalBest>(() => new ConsoleChallengeRiftPersonalBest());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private static readonly ulong IdDefaultValue = 0uL;

	private ulong id_;

	public const int ScoreFieldNumber = 2;

	private static readonly ulong ScoreDefaultValue = 0uL;

	private ulong score_;

	public const int TimestampFieldNumber = 3;

	private static readonly long TimestampDefaultValue = 0L;

	private long timestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleChallengeRiftPersonalBest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[11];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong Id
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return id_;
			}
			return IdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong Score
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return score_;
			}
			return ScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScore => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Timestamp
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return timestamp_;
			}
			return TimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			timestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestamp => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftPersonalBest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftPersonalBest(ConsoleChallengeRiftPersonalBest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		score_ = other.score_;
		timestamp_ = other.timestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftPersonalBest Clone()
	{
		return new ConsoleChallengeRiftPersonalBest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScore()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestamp()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsoleChallengeRiftPersonalBest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsoleChallengeRiftPersonalBest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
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
		if (HasId)
		{
			num ^= Id.GetHashCode();
		}
		if (HasScore)
		{
			num ^= Score.GetHashCode();
		}
		if (HasTimestamp)
		{
			num ^= Timestamp.GetHashCode();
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
		if (HasId)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Id);
		}
		if (HasScore)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(Score);
		}
		if (HasTimestamp)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Timestamp);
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
		if (HasId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Id);
		}
		if (HasScore)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Score);
		}
		if (HasTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsoleChallengeRiftPersonalBest other)
	{
		if (other != null)
		{
			if (other.HasId)
			{
				Id = other.Id;
			}
			if (other.HasScore)
			{
				Score = other.Score;
			}
			if (other.HasTimestamp)
			{
				Timestamp = other.Timestamp;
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
				Id = input.ReadUInt64();
				break;
			case 16u:
				Score = input.ReadUInt64();
				break;
			case 24u:
				Timestamp = input.ReadInt64();
				break;
			}
		}
	}
}
