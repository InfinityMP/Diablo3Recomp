using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EntityId : IMessage<EntityId>, IMessage, IEquatable<EntityId>, IDeepCloneable<EntityId>, IBufferMessage
{
	private static readonly MessageParser<EntityId> _parser = new MessageParser<EntityId>(() => new EntityId());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdHighFieldNumber = 1;

	private static readonly ulong IdHighDefaultValue = 0uL;

	private ulong idHigh_;

	public const int IdLowFieldNumber = 2;

	private static readonly ulong IdLowDefaultValue = 0uL;

	private ulong idLow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EntityId> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IdHigh
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return idHigh_;
			}
			return IdHighDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			idHigh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIdHigh => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IdLow
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return idLow_;
			}
			return IdLowDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			idLow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIdLow => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId(EntityId other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		idHigh_ = other.idHigh_;
		idLow_ = other.idLow_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId Clone()
	{
		return new EntityId(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIdHigh()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIdLow()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityId);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityId other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IdHigh != other.IdHigh)
		{
			return false;
		}
		if (IdLow != other.IdLow)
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
		if (HasIdHigh)
		{
			num ^= IdHigh.GetHashCode();
		}
		if (HasIdLow)
		{
			num ^= IdLow.GetHashCode();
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
		if (HasIdHigh)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(IdHigh);
		}
		if (HasIdLow)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(IdLow);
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
		if (HasIdHigh)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IdHigh);
		}
		if (HasIdLow)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IdLow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityId other)
	{
		if (other != null)
		{
			if (other.HasIdHigh)
			{
				IdHigh = other.IdHigh;
			}
			if (other.HasIdLow)
			{
				IdLow = other.IdLow;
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
				IdHigh = input.ReadUInt64();
				break;
			case 16u:
				IdLow = input.ReadUInt64();
				break;
			}
		}
	}
}
