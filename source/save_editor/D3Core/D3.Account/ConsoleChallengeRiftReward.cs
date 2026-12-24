using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Items;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleChallengeRiftReward : IMessage<ConsoleChallengeRiftReward>, IMessage, IEquatable<ConsoleChallengeRiftReward>, IDeepCloneable<ConsoleChallengeRiftReward>, IBufferMessage
{
	private static readonly MessageParser<ConsoleChallengeRiftReward> _parser = new MessageParser<ConsoleChallengeRiftReward>(() => new ConsoleChallengeRiftReward());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemsFieldNumber = 1;

	private static readonly FieldCodec<SavedItem> _repeated_items_codec = FieldCodec.ForMessage(10u, SavedItem.Parser);

	private readonly RepeatedField<SavedItem> items_ = new RepeatedField<SavedItem>();

	public const int ChallengeRiftFieldNumber = 2;

	private static readonly uint ChallengeRiftDefaultValue = 0u;

	private uint challengeRift_;

	public const int CreateTimeFieldNumber = 3;

	private static readonly uint CreateTimeDefaultValue = 0u;

	private uint createTime_;

	public const int SeasonEarnedFieldNumber = 4;

	private static readonly uint SeasonEarnedDefaultValue = 0u;

	private uint seasonEarned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleChallengeRiftReward> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[10];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SavedItem> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ChallengeRift
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return challengeRift_;
			}
			return ChallengeRiftDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			challengeRift_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeRift => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonEarned
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return seasonEarned_;
			}
			return SeasonEarnedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			seasonEarned_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonEarned => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftReward(ConsoleChallengeRiftReward other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		items_ = other.items_.Clone();
		challengeRift_ = other.challengeRift_;
		createTime_ = other.createTime_;
		seasonEarned_ = other.seasonEarned_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleChallengeRiftReward Clone()
	{
		return new ConsoleChallengeRiftReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeRift()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonEarned()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsoleChallengeRiftReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsoleChallengeRiftReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (ChallengeRift != other.ChallengeRift)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (SeasonEarned != other.SeasonEarned)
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
		num ^= items_.GetHashCode();
		if (HasChallengeRift)
		{
			num ^= ChallengeRift.GetHashCode();
		}
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasSeasonEarned)
		{
			num ^= SeasonEarned.GetHashCode();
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
		items_.WriteTo(ref output, _repeated_items_codec);
		if (HasChallengeRift)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ChallengeRift);
		}
		if (HasCreateTime)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(CreateTime);
		}
		if (HasSeasonEarned)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(SeasonEarned);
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
		num += items_.CalculateSize(_repeated_items_codec);
		if (HasChallengeRift)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ChallengeRift);
		}
		if (HasCreateTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (HasSeasonEarned)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SeasonEarned);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsoleChallengeRiftReward other)
	{
		if (other != null)
		{
			items_.Add(other.items_);
			if (other.HasChallengeRift)
			{
				ChallengeRift = other.ChallengeRift;
			}
			if (other.HasCreateTime)
			{
				CreateTime = other.CreateTime;
			}
			if (other.HasSeasonEarned)
			{
				SeasonEarned = other.SeasonEarned;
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
			case 10u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 16u:
				ChallengeRift = input.ReadUInt32();
				break;
			case 24u:
				CreateTime = input.ReadUInt32();
				break;
			case 32u:
				SeasonEarned = input.ReadUInt32();
				break;
			}
		}
	}
}
