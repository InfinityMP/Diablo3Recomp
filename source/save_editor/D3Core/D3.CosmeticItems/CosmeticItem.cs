using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.CosmeticItems;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CosmeticItem : IMessage<CosmeticItem>, IMessage, IEquatable<CosmeticItem>, IDeepCloneable<CosmeticItem>, IBufferMessage
{
	private static readonly MessageParser<CosmeticItem> _parser = new MessageParser<CosmeticItem>(() => new CosmeticItem());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GbidFieldNumber = 1;

	private static readonly int GbidDefaultValue = 0;

	private int gbid_;

	public const int ExpirationTimeFieldNumber = 2;

	private static readonly long ExpirationTimeDefaultValue = 0L;

	private long expirationTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CosmeticItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CosmeticItemsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Gbid
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbid_;
			}
			return GbidDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbid => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ExpirationTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return expirationTime_;
			}
			return ExpirationTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			expirationTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExpirationTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItem(CosmeticItem other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gbid_ = other.gbid_;
		expirationTime_ = other.expirationTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItem Clone()
	{
		return new CosmeticItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbid()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExpirationTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CosmeticItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CosmeticItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Gbid != other.Gbid)
		{
			return false;
		}
		if (ExpirationTime != other.ExpirationTime)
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
		if (HasGbid)
		{
			num ^= Gbid.GetHashCode();
		}
		if (HasExpirationTime)
		{
			num ^= ExpirationTime.GetHashCode();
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
		if (HasGbid)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(Gbid);
		}
		if (HasExpirationTime)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ExpirationTime);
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
		if (HasGbid)
		{
			num += 5;
		}
		if (HasExpirationTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpirationTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CosmeticItem other)
	{
		if (other != null)
		{
			if (other.HasGbid)
			{
				Gbid = other.Gbid;
			}
			if (other.HasExpirationTime)
			{
				ExpirationTime = other.ExpirationTime;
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
				Gbid = input.ReadSFixed32();
				break;
			case 16u:
				ExpirationTime = input.ReadInt64();
				break;
			}
		}
	}
}
