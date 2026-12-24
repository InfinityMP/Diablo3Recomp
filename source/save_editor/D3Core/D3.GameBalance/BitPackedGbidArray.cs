using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.GameBalance;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class BitPackedGbidArray : IMessage<BitPackedGbidArray>, IMessage, IEquatable<BitPackedGbidArray>, IDeepCloneable<BitPackedGbidArray>, IBufferMessage
{
	private static readonly MessageParser<BitPackedGbidArray> _parser = new MessageParser<BitPackedGbidArray>(() => new BitPackedGbidArray());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ElementsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_elements_codec = FieldCodec.ForSFixed32(13u);

	private readonly RepeatedField<int> elements_ = new RepeatedField<int>();

	public const int BitfieldFieldNumber = 2;

	private static readonly ByteString BitfieldDefaultValue = ByteString.Empty;

	private ByteString bitfield_;

	public const int BitfieldLeadingNullBytesFieldNumber = 3;

	private static readonly int BitfieldLeadingNullBytesDefaultValue = 0;

	private int bitfieldLeadingNullBytes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BitPackedGbidArray> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GameBalanceReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Elements => elements_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString Bitfield
	{
		get
		{
			return bitfield_ ?? BitfieldDefaultValue;
		}
		set
		{
			bitfield_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBitfield => bitfield_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BitfieldLeadingNullBytes
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return bitfieldLeadingNullBytes_;
			}
			return BitfieldLeadingNullBytesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			bitfieldLeadingNullBytes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBitfieldLeadingNullBytes => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray(BitPackedGbidArray other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		elements_ = other.elements_.Clone();
		bitfield_ = other.bitfield_;
		bitfieldLeadingNullBytes_ = other.bitfieldLeadingNullBytes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray Clone()
	{
		return new BitPackedGbidArray(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBitfield()
	{
		bitfield_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBitfieldLeadingNullBytes()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BitPackedGbidArray);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BitPackedGbidArray other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!elements_.Equals(other.elements_))
		{
			return false;
		}
		if (Bitfield != other.Bitfield)
		{
			return false;
		}
		if (BitfieldLeadingNullBytes != other.BitfieldLeadingNullBytes)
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
		num ^= elements_.GetHashCode();
		if (HasBitfield)
		{
			num ^= Bitfield.GetHashCode();
		}
		if (HasBitfieldLeadingNullBytes)
		{
			num ^= BitfieldLeadingNullBytes.GetHashCode();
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
		elements_.WriteTo(ref output, _repeated_elements_codec);
		if (HasBitfield)
		{
			output.WriteRawTag(18);
			output.WriteBytes(Bitfield);
		}
		if (HasBitfieldLeadingNullBytes)
		{
			output.WriteRawTag(24);
			output.WriteInt32(BitfieldLeadingNullBytes);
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
		num += elements_.CalculateSize(_repeated_elements_codec);
		if (HasBitfield)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Bitfield);
		}
		if (HasBitfieldLeadingNullBytes)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BitfieldLeadingNullBytes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BitPackedGbidArray other)
	{
		if (other != null)
		{
			elements_.Add(other.elements_);
			if (other.HasBitfield)
			{
				Bitfield = other.Bitfield;
			}
			if (other.HasBitfieldLeadingNullBytes)
			{
				BitfieldLeadingNullBytes = other.BitfieldLeadingNullBytes;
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
			case 13u:
				elements_.AddEntriesFrom(ref input, _repeated_elements_codec);
				break;
			case 18u:
				Bitfield = input.ReadBytes();
				break;
			case 24u:
				BitfieldLeadingNullBytes = input.ReadInt32();
				break;
			}
		}
	}
}
