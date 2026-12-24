using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Consumable : IMessage<Consumable>, IMessage, IEquatable<Consumable>, IDeepCloneable<Consumable>, IBufferMessage
{
	private static readonly MessageParser<Consumable> _parser = new MessageParser<Consumable>(() => new Consumable());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LicenseInstanceIdFieldNumber = 1;

	private static readonly ulong LicenseInstanceIdDefaultValue = 0uL;

	private ulong licenseInstanceId_;

	public const int LicenseIdFieldNumber = 2;

	private static readonly ulong LicenseIdDefaultValue = 0uL;

	private ulong licenseId_;

	public const int TransactionIdFieldNumber = 3;

	private static readonly ulong TransactionIdDefaultValue = 0uL;

	private ulong transactionId_;

	public const int QuantityFieldNumber = 4;

	private static readonly long QuantityDefaultValue = 0L;

	private long quantity_;

	public const int ConsumeTimeFieldNumber = 5;

	private static readonly long ConsumeTimeDefaultValue = 0L;

	private long consumeTime_;

	public const int RevokeTimeFieldNumber = 6;

	private static readonly long RevokeTimeDefaultValue = 0L;

	private long revokeTime_;

	public const int TypeFieldNumber = 7;

	private static readonly int TypeDefaultValue = 0;

	private int type_;

	public const int DataPersistFlagsFieldNumber = 8;

	private static readonly uint DataPersistFlagsDefaultValue = 0u;

	private uint dataPersistFlags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Consumable> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[15];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LicenseInstanceId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return licenseInstanceId_;
			}
			return LicenseInstanceIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			licenseInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLicenseInstanceId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LicenseId
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return licenseId_;
			}
			return LicenseIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			licenseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLicenseId => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong TransactionId
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return transactionId_;
			}
			return TransactionIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			transactionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTransactionId => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Quantity
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return quantity_;
			}
			return QuantityDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			quantity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuantity => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ConsumeTime
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return consumeTime_;
			}
			return ConsumeTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			consumeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConsumeTime => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RevokeTime
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return revokeTime_;
			}
			return RevokeTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			revokeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRevokeTime => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Type
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DataPersistFlags
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return dataPersistFlags_;
			}
			return DataPersistFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			dataPersistFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDataPersistFlags => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumable()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumable(Consumable other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		licenseInstanceId_ = other.licenseInstanceId_;
		licenseId_ = other.licenseId_;
		transactionId_ = other.transactionId_;
		quantity_ = other.quantity_;
		consumeTime_ = other.consumeTime_;
		revokeTime_ = other.revokeTime_;
		type_ = other.type_;
		dataPersistFlags_ = other.dataPersistFlags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumable Clone()
	{
		return new Consumable(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLicenseInstanceId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLicenseId()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTransactionId()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuantity()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConsumeTime()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRevokeTime()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDataPersistFlags()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Consumable);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Consumable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LicenseInstanceId != other.LicenseInstanceId)
		{
			return false;
		}
		if (LicenseId != other.LicenseId)
		{
			return false;
		}
		if (TransactionId != other.TransactionId)
		{
			return false;
		}
		if (Quantity != other.Quantity)
		{
			return false;
		}
		if (ConsumeTime != other.ConsumeTime)
		{
			return false;
		}
		if (RevokeTime != other.RevokeTime)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (DataPersistFlags != other.DataPersistFlags)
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
		if (HasLicenseInstanceId)
		{
			num ^= LicenseInstanceId.GetHashCode();
		}
		if (HasLicenseId)
		{
			num ^= LicenseId.GetHashCode();
		}
		if (HasTransactionId)
		{
			num ^= TransactionId.GetHashCode();
		}
		if (HasQuantity)
		{
			num ^= Quantity.GetHashCode();
		}
		if (HasConsumeTime)
		{
			num ^= ConsumeTime.GetHashCode();
		}
		if (HasRevokeTime)
		{
			num ^= RevokeTime.GetHashCode();
		}
		if (HasType)
		{
			num ^= Type.GetHashCode();
		}
		if (HasDataPersistFlags)
		{
			num ^= DataPersistFlags.GetHashCode();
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
		if (HasLicenseInstanceId)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(LicenseInstanceId);
		}
		if (HasLicenseId)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(LicenseId);
		}
		if (HasTransactionId)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(TransactionId);
		}
		if (HasQuantity)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Quantity);
		}
		if (HasConsumeTime)
		{
			output.WriteRawTag(40);
			output.WriteInt64(ConsumeTime);
		}
		if (HasRevokeTime)
		{
			output.WriteRawTag(48);
			output.WriteInt64(RevokeTime);
		}
		if (HasType)
		{
			output.WriteRawTag(56);
			output.WriteInt32(Type);
		}
		if (HasDataPersistFlags)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(DataPersistFlags);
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
		if (HasLicenseInstanceId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LicenseInstanceId);
		}
		if (HasLicenseId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LicenseId);
		}
		if (HasTransactionId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TransactionId);
		}
		if (HasQuantity)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Quantity);
		}
		if (HasConsumeTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ConsumeTime);
		}
		if (HasRevokeTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RevokeTime);
		}
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (HasDataPersistFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DataPersistFlags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Consumable other)
	{
		if (other != null)
		{
			if (other.HasLicenseInstanceId)
			{
				LicenseInstanceId = other.LicenseInstanceId;
			}
			if (other.HasLicenseId)
			{
				LicenseId = other.LicenseId;
			}
			if (other.HasTransactionId)
			{
				TransactionId = other.TransactionId;
			}
			if (other.HasQuantity)
			{
				Quantity = other.Quantity;
			}
			if (other.HasConsumeTime)
			{
				ConsumeTime = other.ConsumeTime;
			}
			if (other.HasRevokeTime)
			{
				RevokeTime = other.RevokeTime;
			}
			if (other.HasType)
			{
				Type = other.Type;
			}
			if (other.HasDataPersistFlags)
			{
				DataPersistFlags = other.DataPersistFlags;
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
				LicenseInstanceId = input.ReadUInt64();
				break;
			case 16u:
				LicenseId = input.ReadUInt64();
				break;
			case 24u:
				TransactionId = input.ReadUInt64();
				break;
			case 32u:
				Quantity = input.ReadInt64();
				break;
			case 40u:
				ConsumeTime = input.ReadInt64();
				break;
			case 48u:
				RevokeTime = input.ReadInt64();
				break;
			case 56u:
				Type = input.ReadInt32();
				break;
			case 64u:
				DataPersistFlags = input.ReadUInt32();
				break;
			}
		}
	}
}
