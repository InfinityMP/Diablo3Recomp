using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AchievementUpdateRecord : IMessage<AchievementUpdateRecord>, IMessage, IEquatable<AchievementUpdateRecord>, IDeepCloneable<AchievementUpdateRecord>, IBufferMessage
{
	private static readonly MessageParser<AchievementUpdateRecord> _parser = new MessageParser<AchievementUpdateRecord>(() => new AchievementUpdateRecord());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AchievementIdFieldNumber = 1;

	private static readonly ulong AchievementIdDefaultValue = 0uL;

	private ulong achievementId_;

	public const int CompletionFieldNumber = 2;

	private static readonly int CompletionDefaultValue = 0;

	private int completion_;

	public const int AchievementSetFieldNumber = 3;

	private static readonly uint AchievementSetDefaultValue = 0u;

	private uint achievementSet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementUpdateRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AchievementId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return achievementId_;
			}
			return AchievementIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			achievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAchievementId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Completion
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return completion_;
			}
			return CompletionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			completion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCompletion => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AchievementSet
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return achievementSet_;
			}
			return AchievementSetDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			achievementSet_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAchievementSet => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementUpdateRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementUpdateRecord(AchievementUpdateRecord other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		achievementId_ = other.achievementId_;
		completion_ = other.completion_;
		achievementSet_ = other.achievementSet_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementUpdateRecord Clone()
	{
		return new AchievementUpdateRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAchievementId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCompletion()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAchievementSet()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementUpdateRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementUpdateRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AchievementId != other.AchievementId)
		{
			return false;
		}
		if (Completion != other.Completion)
		{
			return false;
		}
		if (AchievementSet != other.AchievementSet)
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
		if (HasAchievementId)
		{
			num ^= AchievementId.GetHashCode();
		}
		if (HasCompletion)
		{
			num ^= Completion.GetHashCode();
		}
		if (HasAchievementSet)
		{
			num ^= AchievementSet.GetHashCode();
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
		if (HasAchievementId)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(AchievementId);
		}
		if (HasCompletion)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Completion);
		}
		if (HasAchievementSet)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(AchievementSet);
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
		if (HasAchievementId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AchievementId);
		}
		if (HasCompletion)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Completion);
		}
		if (HasAchievementSet)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AchievementSet);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementUpdateRecord other)
	{
		if (other != null)
		{
			if (other.HasAchievementId)
			{
				AchievementId = other.AchievementId;
			}
			if (other.HasCompletion)
			{
				Completion = other.Completion;
			}
			if (other.HasAchievementSet)
			{
				AchievementSet = other.AchievementSet;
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
				AchievementId = input.ReadUInt64();
				break;
			case 16u:
				Completion = input.ReadInt32();
				break;
			case 24u:
				AchievementSet = input.ReadUInt32();
				break;
			}
		}
	}
}
