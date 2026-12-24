using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AvengerVictim : IMessage<AvengerVictim>, IMessage, IEquatable<AvengerVictim>, IDeepCloneable<AvengerVictim>, IBufferMessage
{
	private static readonly MessageParser<AvengerVictim> _parser = new MessageParser<AvengerVictim>(() => new AvengerVictim());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GbidClassFieldNumber = 1;

	private static readonly uint GbidClassDefaultValue = 0u;

	private uint gbidClass_;

	public const int IsFemaleFieldNumber = 2;

	private static readonly bool IsFemaleDefaultValue = false;

	private bool isFemale_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AvengerVictim> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GbidClass
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbidClass_;
			}
			return GbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidClass => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFemale
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return isFemale_;
			}
			return IsFemaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			isFemale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsFemale => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerVictim()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerVictim(AvengerVictim other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gbidClass_ = other.gbidClass_;
		isFemale_ = other.isFemale_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerVictim Clone()
	{
		return new AvengerVictim(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidClass()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsFemale()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AvengerVictim);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvengerVictim other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GbidClass != other.GbidClass)
		{
			return false;
		}
		if (IsFemale != other.IsFemale)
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
		if (HasGbidClass)
		{
			num ^= GbidClass.GetHashCode();
		}
		if (HasIsFemale)
		{
			num ^= IsFemale.GetHashCode();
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
		if (HasGbidClass)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(GbidClass);
		}
		if (HasIsFemale)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsFemale);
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
		if (HasGbidClass)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GbidClass);
		}
		if (HasIsFemale)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvengerVictim other)
	{
		if (other != null)
		{
			if (other.HasGbidClass)
			{
				GbidClass = other.GbidClass;
			}
			if (other.HasIsFemale)
			{
				IsFemale = other.IsFemale;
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
				GbidClass = input.ReadUInt32();
				break;
			case 16u:
				IsFemale = input.ReadBool();
				break;
			}
		}
	}
}
