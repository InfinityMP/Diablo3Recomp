using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeliveredRewards : IMessage<DeliveredRewards>, IMessage, IEquatable<DeliveredRewards>, IDeepCloneable<DeliveredRewards>, IBufferMessage
{
	private static readonly MessageParser<DeliveredRewards> _parser = new MessageParser<DeliveredRewards>(() => new DeliveredRewards());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AchievementRewardFieldNumber = 1;

	private static readonly FieldCodec<DeliveredAchievementReward> _repeated_achievementReward_codec = FieldCodec.ForMessage(10u, DeliveredAchievementReward.Parser);

	private readonly RepeatedField<DeliveredAchievementReward> achievementReward_ = new RepeatedField<DeliveredAchievementReward>();

	public const int EntitledRewardLicenseBitsFieldNumber = 2;

	private static readonly uint EntitledRewardLicenseBitsDefaultValue = 0u;

	private uint entitledRewardLicenseBits_;

	public const int OutstandingRewardLicenseBitsFieldNumber = 3;

	private static readonly uint OutstandingRewardLicenseBitsDefaultValue = 0u;

	private uint outstandingRewardLicenseBits_;

	public const int LegacyAchievementsToDeliverFieldNumber = 4;

	private static readonly FieldCodec<ulong> _repeated_legacyAchievementsToDeliver_codec = FieldCodec.ForFixed64(33u);

	private readonly RepeatedField<ulong> legacyAchievementsToDeliver_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DeliveredRewards> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[14];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DeliveredAchievementReward> AchievementReward => achievementReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EntitledRewardLicenseBits
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return entitledRewardLicenseBits_;
			}
			return EntitledRewardLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			entitledRewardLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEntitledRewardLicenseBits => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OutstandingRewardLicenseBits
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return outstandingRewardLicenseBits_;
			}
			return OutstandingRewardLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			outstandingRewardLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutstandingRewardLicenseBits => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> LegacyAchievementsToDeliver => legacyAchievementsToDeliver_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredRewards()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredRewards(DeliveredRewards other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		achievementReward_ = other.achievementReward_.Clone();
		entitledRewardLicenseBits_ = other.entitledRewardLicenseBits_;
		outstandingRewardLicenseBits_ = other.outstandingRewardLicenseBits_;
		legacyAchievementsToDeliver_ = other.legacyAchievementsToDeliver_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredRewards Clone()
	{
		return new DeliveredRewards(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEntitledRewardLicenseBits()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutstandingRewardLicenseBits()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DeliveredRewards);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DeliveredRewards other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!achievementReward_.Equals(other.achievementReward_))
		{
			return false;
		}
		if (EntitledRewardLicenseBits != other.EntitledRewardLicenseBits)
		{
			return false;
		}
		if (OutstandingRewardLicenseBits != other.OutstandingRewardLicenseBits)
		{
			return false;
		}
		if (!legacyAchievementsToDeliver_.Equals(other.legacyAchievementsToDeliver_))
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
		num ^= achievementReward_.GetHashCode();
		if (HasEntitledRewardLicenseBits)
		{
			num ^= EntitledRewardLicenseBits.GetHashCode();
		}
		if (HasOutstandingRewardLicenseBits)
		{
			num ^= OutstandingRewardLicenseBits.GetHashCode();
		}
		num ^= legacyAchievementsToDeliver_.GetHashCode();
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
		achievementReward_.WriteTo(ref output, _repeated_achievementReward_codec);
		if (HasEntitledRewardLicenseBits)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(EntitledRewardLicenseBits);
		}
		if (HasOutstandingRewardLicenseBits)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(OutstandingRewardLicenseBits);
		}
		legacyAchievementsToDeliver_.WriteTo(ref output, _repeated_legacyAchievementsToDeliver_codec);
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
		num += achievementReward_.CalculateSize(_repeated_achievementReward_codec);
		if (HasEntitledRewardLicenseBits)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EntitledRewardLicenseBits);
		}
		if (HasOutstandingRewardLicenseBits)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OutstandingRewardLicenseBits);
		}
		num += legacyAchievementsToDeliver_.CalculateSize(_repeated_legacyAchievementsToDeliver_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DeliveredRewards other)
	{
		if (other != null)
		{
			achievementReward_.Add(other.achievementReward_);
			if (other.HasEntitledRewardLicenseBits)
			{
				EntitledRewardLicenseBits = other.EntitledRewardLicenseBits;
			}
			if (other.HasOutstandingRewardLicenseBits)
			{
				OutstandingRewardLicenseBits = other.OutstandingRewardLicenseBits;
			}
			legacyAchievementsToDeliver_.Add(other.legacyAchievementsToDeliver_);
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
				achievementReward_.AddEntriesFrom(ref input, _repeated_achievementReward_codec);
				break;
			case 16u:
				EntitledRewardLicenseBits = input.ReadUInt32();
				break;
			case 24u:
				OutstandingRewardLicenseBits = input.ReadUInt32();
				break;
			case 33u:
			case 34u:
				legacyAchievementsToDeliver_.AddEntriesFrom(ref input, _repeated_legacyAchievementsToDeliver_codec);
				break;
			}
		}
	}
}
