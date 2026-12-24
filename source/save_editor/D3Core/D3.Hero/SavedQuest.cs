using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedQuest : IMessage<SavedQuest>, IMessage, IEquatable<SavedQuest>, IDeepCloneable<SavedQuest>, IBufferMessage
{
	private static readonly MessageParser<SavedQuest> _parser = new MessageParser<SavedQuest>(() => new SavedQuest());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoQuestFieldNumber = 1;

	private static readonly int SnoQuestDefaultValue = -1;

	private int snoQuest_;

	public const int DifficultyDeprecatedFieldNumber = 2;

	private static readonly int DifficultyDeprecatedDefaultValue = 0;

	private int difficultyDeprecated_;

	public const int CurrentStepUidFieldNumber = 3;

	private static readonly int CurrentStepUidDefaultValue = -1;

	private int currentStepUid_;

	public const int ObjectiveStateFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_objectiveState_codec = FieldCodec.ForSInt32(34u);

	private readonly RepeatedField<int> objectiveState_ = new RepeatedField<int>();

	public const int FailureConditionStateFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_failureConditionState_codec = FieldCodec.ForSInt32(42u);

	private readonly RepeatedField<int> failureConditionState_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedQuest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[5];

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
	public int CurrentStepUid
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return currentStepUid_;
			}
			return CurrentStepUidDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			currentStepUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCurrentStepUid => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ObjectiveState => objectiveState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FailureConditionState => failureConditionState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedQuest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedQuest(SavedQuest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoQuest_ = other.snoQuest_;
		difficultyDeprecated_ = other.difficultyDeprecated_;
		currentStepUid_ = other.currentStepUid_;
		objectiveState_ = other.objectiveState_.Clone();
		failureConditionState_ = other.failureConditionState_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedQuest Clone()
	{
		return new SavedQuest(this);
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
	public void ClearCurrentStepUid()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedQuest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedQuest other)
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
		if (CurrentStepUid != other.CurrentStepUid)
		{
			return false;
		}
		if (!objectiveState_.Equals(other.objectiveState_))
		{
			return false;
		}
		if (!failureConditionState_.Equals(other.failureConditionState_))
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
		if (HasCurrentStepUid)
		{
			num ^= CurrentStepUid.GetHashCode();
		}
		num ^= objectiveState_.GetHashCode();
		num ^= failureConditionState_.GetHashCode();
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
		if (HasCurrentStepUid)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(CurrentStepUid);
		}
		objectiveState_.WriteTo(ref output, _repeated_objectiveState_codec);
		failureConditionState_.WriteTo(ref output, _repeated_failureConditionState_codec);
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
		if (HasCurrentStepUid)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(CurrentStepUid);
		}
		num += objectiveState_.CalculateSize(_repeated_objectiveState_codec);
		num += failureConditionState_.CalculateSize(_repeated_failureConditionState_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedQuest other)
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
			if (other.HasCurrentStepUid)
			{
				CurrentStepUid = other.CurrentStepUid;
			}
			objectiveState_.Add(other.objectiveState_);
			failureConditionState_.Add(other.failureConditionState_);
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
				CurrentStepUid = input.ReadSInt32();
				break;
			case 32u:
			case 34u:
				objectiveState_.AddEntriesFrom(ref input, _repeated_objectiveState_codec);
				break;
			case 40u:
			case 42u:
				failureConditionState_.AddEntriesFrom(ref input, _repeated_failureConditionState_codec);
				break;
			}
		}
	}
}
