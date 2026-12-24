using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class QuestRewardHistoryEntry : IMessage<QuestRewardHistoryEntry>, IMessage, IEquatable<QuestRewardHistoryEntry>, IDeepCloneable<QuestRewardHistoryEntry>, IBufferMessage
{
	private static readonly MessageParser<QuestRewardHistoryEntry> _parser = new MessageParser<QuestRewardHistoryEntry>(() => new QuestRewardHistoryEntry());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoQuestFieldNumber = 1;

	private static readonly int SnoQuestDefaultValue = -1;

	private int snoQuest_;

	public const int StepUidFieldNumber = 2;

	private static readonly int StepUidDefaultValue = -1;

	private int stepUid_;

	public const int DifficultyDeprecatedFieldNumber = 3;

	private static readonly int DifficultyDeprecatedDefaultValue = 0;

	private int difficultyDeprecated_;

	public const int DifficultyFlagsFieldNumber = 4;

	private static readonly uint DifficultyFlagsDefaultValue = 0u;

	private uint difficultyFlags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestRewardHistoryEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoQuest
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return snoQuest_;
			}
			return SnoQuestDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			snoQuest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoQuest => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepUid
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return stepUid_;
			}
			return StepUidDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			stepUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStepUid => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return difficultyDeprecated_;
			}
			return DifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			difficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDifficultyDeprecated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DifficultyFlags
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return difficultyFlags_;
			}
			return DifficultyFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			difficultyFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDifficultyFlags => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryEntry(QuestRewardHistoryEntry other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoQuest_ = other.snoQuest_;
		stepUid_ = other.stepUid_;
		difficultyDeprecated_ = other.difficultyDeprecated_;
		difficultyFlags_ = other.difficultyFlags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryEntry Clone()
	{
		return new QuestRewardHistoryEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoQuest()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStepUid()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDifficultyDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDifficultyFlags()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestRewardHistoryEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestRewardHistoryEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SnoQuest != other.SnoQuest)
		{
			return false;
		}
		if (StepUid != other.StepUid)
		{
			return false;
		}
		if (DifficultyDeprecated != other.DifficultyDeprecated)
		{
			return false;
		}
		if (DifficultyFlags != other.DifficultyFlags)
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
		if (HasSnoQuest)
		{
			num ^= SnoQuest.GetHashCode();
		}
		if (HasStepUid)
		{
			num ^= StepUid.GetHashCode();
		}
		if (HasDifficultyDeprecated)
		{
			num ^= DifficultyDeprecated.GetHashCode();
		}
		if (HasDifficultyFlags)
		{
			num ^= DifficultyFlags.GetHashCode();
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
		if (HasSnoQuest)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(SnoQuest);
		}
		if (HasStepUid)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(StepUid);
		}
		if (HasDifficultyDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(DifficultyDeprecated);
		}
		if (HasDifficultyFlags)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(DifficultyFlags);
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
		if (HasSnoQuest)
		{
			num += 5;
		}
		if (HasStepUid)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(StepUid);
		}
		if (HasDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(DifficultyDeprecated);
		}
		if (HasDifficultyFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DifficultyFlags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestRewardHistoryEntry other)
	{
		if (other != null)
		{
			if (other.HasSnoQuest)
			{
				SnoQuest = other.SnoQuest;
			}
			if (other.HasStepUid)
			{
				StepUid = other.StepUid;
			}
			if (other.HasDifficultyDeprecated)
			{
				DifficultyDeprecated = other.DifficultyDeprecated;
			}
			if (other.HasDifficultyFlags)
			{
				DifficultyFlags = other.DifficultyFlags;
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
			case 13u:
				SnoQuest = input.ReadSFixed32();
				break;
			case 16u:
				StepUid = input.ReadSInt32();
				break;
			case 24u:
				DifficultyDeprecated = input.ReadSInt32();
				break;
			case 32u:
				DifficultyFlags = input.ReadUInt32();
				break;
			}
		}
	}
}
