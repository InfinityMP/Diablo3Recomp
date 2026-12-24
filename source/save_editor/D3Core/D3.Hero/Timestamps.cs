using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Timestamps : IMessage<Timestamps>, IMessage, IEquatable<Timestamps>, IDeepCloneable<Timestamps>, IBufferMessage
{
	private static readonly MessageParser<Timestamps> _parser = new MessageParser<Timestamps>(() => new Timestamps());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CreateTimeFieldNumber = 1;

	private static readonly long CreateTimeDefaultValue = 0L;

	private long createTime_;

	public const int DeleteTimeFieldNumber = 2;

	private static readonly long DeleteTimeDefaultValue = 0L;

	private long deleteTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Timestamps> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[10];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CreateTime
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DeleteTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return deleteTime_;
			}
			return DeleteTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			deleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeleteTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamps()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamps(Timestamps other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		createTime_ = other.createTime_;
		deleteTime_ = other.deleteTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamps Clone()
	{
		return new Timestamps(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeleteTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Timestamps);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Timestamps other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (DeleteTime != other.DeleteTime)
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
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasDeleteTime)
		{
			num ^= DeleteTime.GetHashCode();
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
		if (HasCreateTime)
		{
			output.WriteRawTag(8);
			output.WriteSInt64(CreateTime);
		}
		if (HasDeleteTime)
		{
			output.WriteRawTag(16);
			output.WriteSInt64(DeleteTime);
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
		if (HasCreateTime)
		{
			num += 1 + CodedOutputStream.ComputeSInt64Size(CreateTime);
		}
		if (HasDeleteTime)
		{
			num += 1 + CodedOutputStream.ComputeSInt64Size(DeleteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Timestamps other)
	{
		if (other != null)
		{
			if (other.HasCreateTime)
			{
				CreateTime = other.CreateTime;
			}
			if (other.HasDeleteTime)
			{
				DeleteTime = other.DeleteTime;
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
				CreateTime = input.ReadSInt64();
				break;
			case 16u:
				DeleteTime = input.ReadSInt64();
				break;
			}
		}
	}
}
