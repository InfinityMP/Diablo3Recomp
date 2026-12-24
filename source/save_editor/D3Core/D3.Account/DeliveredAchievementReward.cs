using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeliveredAchievementReward : IMessage<DeliveredAchievementReward>, IMessage, IEquatable<DeliveredAchievementReward>, IDeepCloneable<DeliveredAchievementReward>, IBufferMessage
{
	private static readonly MessageParser<DeliveredAchievementReward> _parser = new MessageParser<DeliveredAchievementReward>(() => new DeliveredAchievementReward());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AchievementIdFieldNumber = 1;

	private static readonly ulong AchievementIdDefaultValue = 0uL;

	private ulong achievementId_;

	public const int SetIdFieldNumber = 2;

	private static readonly int SetIdDefaultValue = 0;

	private int setId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DeliveredAchievementReward> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[13];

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
	public int SetId
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return setId_;
			}
			return SetIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			setId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSetId => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredAchievementReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredAchievementReward(DeliveredAchievementReward other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		achievementId_ = other.achievementId_;
		setId_ = other.setId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredAchievementReward Clone()
	{
		return new DeliveredAchievementReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAchievementId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSetId()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DeliveredAchievementReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DeliveredAchievementReward other)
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
		if (SetId != other.SetId)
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
		if (HasSetId)
		{
			num ^= SetId.GetHashCode();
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
			output.WriteRawTag(9);
			output.WriteFixed64(AchievementId);
		}
		if (HasSetId)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SetId);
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
			num += 9;
		}
		if (HasSetId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SetId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DeliveredAchievementReward other)
	{
		if (other != null)
		{
			if (other.HasAchievementId)
			{
				AchievementId = other.AchievementId;
			}
			if (other.HasSetId)
			{
				SetId = other.SetId;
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
			case 9u:
				AchievementId = input.ReadFixed64();
				break;
			case 16u:
				SetId = input.ReadInt32();
				break;
			}
		}
	}
}
