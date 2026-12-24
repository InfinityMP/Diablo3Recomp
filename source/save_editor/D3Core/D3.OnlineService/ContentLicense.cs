using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ContentLicense : IMessage<ContentLicense>, IMessage, IEquatable<ContentLicense>, IDeepCloneable<ContentLicense>, IBufferMessage
{
	private static readonly MessageParser<ContentLicense> _parser = new MessageParser<ContentLicense>(() => new ContentLicense());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private static readonly int IdDefaultValue = 0;

	private int id_;

	public const int ExpireTimeFieldNumber = 2;

	private static readonly ulong ExpireTimeDefaultValue = 0uL;

	private ulong expireTime_;

	public const int QuantityFieldNumber = 3;

	private static readonly uint QuantityDefaultValue = 0u;

	private uint quantity_;

	public const int PropertyFlagsFieldNumber = 4;

	private static readonly uint PropertyFlagsDefaultValue = 0u;

	private uint propertyFlags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ContentLicense> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[12];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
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
	public ulong ExpireTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return expireTime_;
			}
			return ExpireTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExpireTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Quantity
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return quantity_;
			}
			return QuantityDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			quantity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuantity => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PropertyFlags
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return propertyFlags_;
			}
			return PropertyFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			propertyFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPropertyFlags => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentLicense()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentLicense(ContentLicense other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		expireTime_ = other.expireTime_;
		quantity_ = other.quantity_;
		propertyFlags_ = other.propertyFlags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentLicense Clone()
	{
		return new ContentLicense(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExpireTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuantity()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPropertyFlags()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ContentLicense);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ContentLicense other)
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
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (Quantity != other.Quantity)
		{
			return false;
		}
		if (PropertyFlags != other.PropertyFlags)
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
		if (HasExpireTime)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (HasQuantity)
		{
			num ^= Quantity.GetHashCode();
		}
		if (HasPropertyFlags)
		{
			num ^= PropertyFlags.GetHashCode();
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
			output.WriteInt32(Id);
		}
		if (HasExpireTime)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(ExpireTime);
		}
		if (HasQuantity)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(Quantity);
		}
		if (HasPropertyFlags)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(PropertyFlags);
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
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HasExpireTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ExpireTime);
		}
		if (HasQuantity)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Quantity);
		}
		if (HasPropertyFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PropertyFlags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ContentLicense other)
	{
		if (other != null)
		{
			if (other.HasId)
			{
				Id = other.Id;
			}
			if (other.HasExpireTime)
			{
				ExpireTime = other.ExpireTime;
			}
			if (other.HasQuantity)
			{
				Quantity = other.Quantity;
			}
			if (other.HasPropertyFlags)
			{
				PropertyFlags = other.PropertyFlags;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				ExpireTime = input.ReadUInt64();
				break;
			case 24u:
				Quantity = input.ReadUInt32();
				break;
			case 32u:
				PropertyFlags = input.ReadUInt32();
				break;
			}
		}
	}
}
