using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class QuestHistoryEntry : IMessage<QuestHistoryEntry>, IMessage, IEquatable<QuestHistoryEntry>, IDeepCloneable<QuestHistoryEntry>, IBufferMessage
{
	private static readonly MessageParser<QuestHistoryEntry> _parser = new MessageParser<QuestHistoryEntry>(() => new QuestHistoryEntry());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoQuestFieldNumber = 1;

	private static readonly int SnoQuestDefaultValue = -1;

	private int snoQuest_;

	public const int DifficultyDeprecatedFieldNumber = 2;

	private static readonly int DifficultyDeprecatedDefaultValue = 0;

	private int difficultyDeprecated_;

	public const int HighestPlayedQuestStepFieldNumber = 3;

	private static readonly int HighestPlayedQuestStepDefaultValue = -3;

	private int highestPlayedQuestStep_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestHistoryEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[3];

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
	public int DifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return difficultyDeprecated_;
			}
			return DifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			difficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDifficultyDeprecated => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestPlayedQuestStep
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return highestPlayedQuestStep_;
			}
			return HighestPlayedQuestStepDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			highestPlayedQuestStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestPlayedQuestStep => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestHistoryEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestHistoryEntry(QuestHistoryEntry other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoQuest_ = other.snoQuest_;
		difficultyDeprecated_ = other.difficultyDeprecated_;
		highestPlayedQuestStep_ = other.highestPlayedQuestStep_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestHistoryEntry Clone()
	{
		return new QuestHistoryEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoQuest()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDifficultyDeprecated()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestPlayedQuestStep()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestHistoryEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestHistoryEntry other)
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
		if (DifficultyDeprecated != other.DifficultyDeprecated)
		{
			return false;
		}
		if (HighestPlayedQuestStep != other.HighestPlayedQuestStep)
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
		if (HasDifficultyDeprecated)
		{
			num ^= DifficultyDeprecated.GetHashCode();
		}
		if (HasHighestPlayedQuestStep)
		{
			num ^= HighestPlayedQuestStep.GetHashCode();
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
		if (HasDifficultyDeprecated)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(DifficultyDeprecated);
		}
		if (HasHighestPlayedQuestStep)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(HighestPlayedQuestStep);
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
		if (HasDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(DifficultyDeprecated);
		}
		if (HasHighestPlayedQuestStep)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HighestPlayedQuestStep);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestHistoryEntry other)
	{
		if (other != null)
		{
			if (other.HasSnoQuest)
			{
				SnoQuest = other.SnoQuest;
			}
			if (other.HasDifficultyDeprecated)
			{
				DifficultyDeprecated = other.DifficultyDeprecated;
			}
			if (other.HasHighestPlayedQuestStep)
			{
				HighestPlayedQuestStep = other.HighestPlayedQuestStep;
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
				DifficultyDeprecated = input.ReadSInt32();
				break;
			case 24u:
				HighestPlayedQuestStep = input.ReadSInt32();
				break;
			}
		}
	}
}
