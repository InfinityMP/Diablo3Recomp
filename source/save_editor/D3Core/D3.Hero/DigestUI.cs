using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DigestUI : IMessage<DigestUI>, IMessage, IEquatable<DigestUI>, IDeepCloneable<DigestUI>, IBufferMessage
{
	private static readonly MessageParser<DigestUI> _parser = new MessageParser<DigestUI>(() => new DigestUI());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LastPlayedActFieldNumber = 1;

	private static readonly int LastPlayedActDefaultValue = 0;

	private int lastPlayedAct_;

	public const int HighestUnlockedActFieldNumber = 2;

	private static readonly int HighestUnlockedActDefaultValue = 0;

	private int highestUnlockedAct_;

	public const int LastPlayedDifficultyDeprecatedFieldNumber = 3;

	private static readonly int LastPlayedDifficultyDeprecatedDefaultValue = 0;

	private int lastPlayedDifficultyDeprecated_;

	public const int HighestUnlockedDifficultyDeprecatedFieldNumber = 4;

	private static readonly int HighestUnlockedDifficultyDeprecatedDefaultValue = 0;

	private int highestUnlockedDifficultyDeprecated_;

	public const int LastPlayedQuestFieldNumber = 5;

	private static readonly int LastPlayedQuestDefaultValue = 0;

	private int lastPlayedQuest_;

	public const int LastPlayedQuestStepFieldNumber = 6;

	private static readonly int LastPlayedQuestStepDefaultValue = 0;

	private int lastPlayedQuestStep_;

	public const int TimePlayedFieldNumber = 7;

	private static readonly uint TimePlayedDefaultValue = 0u;

	private uint timePlayed_;

	public const int HighestCompletedDifficultyDeprecatedFieldNumber = 8;

	private static readonly int HighestCompletedDifficultyDeprecatedDefaultValue = 0;

	private int highestCompletedDifficultyDeprecated_;

	public const int LastPlayedModeDeprecatedFieldNumber = 9;

	private static readonly uint LastPlayedModeDeprecatedDefaultValue = 0u;

	private uint lastPlayedModeDeprecated_;

	public const int HighestSoloRiftCompletedFieldNumber = 10;

	private static readonly uint HighestSoloRiftCompletedDefaultValue = 0u;

	private uint highestSoloRiftCompleted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DigestUI> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedAct
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return lastPlayedAct_;
			}
			return LastPlayedActDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			lastPlayedAct_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedAct => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestUnlockedAct
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return highestUnlockedAct_;
			}
			return HighestUnlockedActDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			highestUnlockedAct_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestUnlockedAct => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return lastPlayedDifficultyDeprecated_;
			}
			return LastPlayedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			lastPlayedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedDifficultyDeprecated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestUnlockedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return highestUnlockedDifficultyDeprecated_;
			}
			return HighestUnlockedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			highestUnlockedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestUnlockedDifficultyDeprecated => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedQuest
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return lastPlayedQuest_;
			}
			return LastPlayedQuestDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			lastPlayedQuest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedQuest => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedQuestStep
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return lastPlayedQuestStep_;
			}
			return LastPlayedQuestStepDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			lastPlayedQuestStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedQuestStep => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TimePlayed
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return timePlayed_;
			}
			return TimePlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			timePlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimePlayed => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestCompletedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return highestCompletedDifficultyDeprecated_;
			}
			return HighestCompletedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			highestCompletedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestCompletedDifficultyDeprecated => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastPlayedModeDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return lastPlayedModeDeprecated_;
			}
			return LastPlayedModeDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			lastPlayedModeDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedModeDeprecated => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestSoloRiftCompleted
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return highestSoloRiftCompleted_;
			}
			return HighestSoloRiftCompletedDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			highestSoloRiftCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestSoloRiftCompleted => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DigestUI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DigestUI(DigestUI other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		lastPlayedAct_ = other.lastPlayedAct_;
		highestUnlockedAct_ = other.highestUnlockedAct_;
		lastPlayedDifficultyDeprecated_ = other.lastPlayedDifficultyDeprecated_;
		highestUnlockedDifficultyDeprecated_ = other.highestUnlockedDifficultyDeprecated_;
		lastPlayedQuest_ = other.lastPlayedQuest_;
		lastPlayedQuestStep_ = other.lastPlayedQuestStep_;
		timePlayed_ = other.timePlayed_;
		highestCompletedDifficultyDeprecated_ = other.highestCompletedDifficultyDeprecated_;
		lastPlayedModeDeprecated_ = other.lastPlayedModeDeprecated_;
		highestSoloRiftCompleted_ = other.highestSoloRiftCompleted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DigestUI Clone()
	{
		return new DigestUI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedAct()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestUnlockedAct()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedDifficultyDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestUnlockedDifficultyDeprecated()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedQuest()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedQuestStep()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimePlayed()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestCompletedDifficultyDeprecated()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedModeDeprecated()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestSoloRiftCompleted()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DigestUI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DigestUI other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (LastPlayedModeDeprecated != other.LastPlayedModeDeprecated)
		{
			return false;
		}
		if (HighestSoloRiftCompleted != other.HighestSoloRiftCompleted)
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
		if (HasLastPlayedModeDeprecated)
		{
			num ^= LastPlayedModeDeprecated.GetHashCode();
		}
		if (HasHighestSoloRiftCompleted)
		{
			num ^= HighestSoloRiftCompleted.GetHashCode();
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
		if (HasLastPlayedAct)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(LastPlayedAct);
		}
		if (HasHighestUnlockedAct)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(HighestUnlockedAct);
		}
		if (HasLastPlayedDifficultyDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(LastPlayedDifficultyDeprecated);
		}
		if (HasHighestUnlockedDifficultyDeprecated)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(HighestUnlockedDifficultyDeprecated);
		}
		if (HasLastPlayedQuest)
		{
			output.WriteRawTag(45);
			output.WriteSFixed32(LastPlayedQuest);
		}
		if (HasLastPlayedQuestStep)
		{
			output.WriteRawTag(48);
			output.WriteSInt32(LastPlayedQuestStep);
		}
		if (HasTimePlayed)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(TimePlayed);
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			output.WriteRawTag(64);
			output.WriteSInt32(HighestCompletedDifficultyDeprecated);
		}
		if (HasLastPlayedModeDeprecated)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(LastPlayedModeDeprecated);
		}
		if (HasHighestSoloRiftCompleted)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(HighestSoloRiftCompleted);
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
			num += 1 + CodedOutputStream.ComputeSInt32Size(HighestCompletedDifficultyDeprecated);
		}
		if (HasLastPlayedModeDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastPlayedModeDeprecated);
		}
		if (HasHighestSoloRiftCompleted)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestSoloRiftCompleted);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DigestUI other)
	{
		if (other != null)
		{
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
			if (other.HasLastPlayedModeDeprecated)
			{
				LastPlayedModeDeprecated = other.LastPlayedModeDeprecated;
			}
			if (other.HasHighestSoloRiftCompleted)
			{
				HighestSoloRiftCompleted = other.HighestSoloRiftCompleted;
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
				LastPlayedAct = input.ReadSInt32();
				break;
			case 16u:
				HighestUnlockedAct = input.ReadSInt32();
				break;
			case 24u:
				LastPlayedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 32u:
				HighestUnlockedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 45u:
				LastPlayedQuest = input.ReadSFixed32();
				break;
			case 48u:
				LastPlayedQuestStep = input.ReadSInt32();
				break;
			case 56u:
				TimePlayed = input.ReadUInt32();
				break;
			case 64u:
				HighestCompletedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 72u:
				LastPlayedModeDeprecated = input.ReadUInt32();
				break;
			case 80u:
				HighestSoloRiftCompleted = input.ReadUInt32();
				break;
			}
		}
	}
}
