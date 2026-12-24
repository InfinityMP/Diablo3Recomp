using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.GameBalance;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.AttributeSerializer;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedAttributes : IMessage<SavedAttributes>, IMessage, IEquatable<SavedAttributes>, IDeepCloneable<SavedAttributes>, IBufferMessage
{
	private static readonly MessageParser<SavedAttributes> _parser = new MessageParser<SavedAttributes>(() => new SavedAttributes());

	private UnknownFieldSet _unknownFields;

	public const int GbHandleFieldNumber = 1;

	private Handle gbHandle_;

	public const int AttributesFieldNumber = 2;

	private static readonly FieldCodec<SavedAttribute> _repeated_attributes_codec = FieldCodec.ForMessage(18u, SavedAttribute.Parser);

	private readonly RepeatedField<SavedAttribute> attributes_ = new RepeatedField<SavedAttribute>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedAttributes> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AttributeSerializerReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Handle GbHandle
	{
		get
		{
			return gbHandle_;
		}
		set
		{
			gbHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SavedAttribute> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes(SavedAttributes other)
		: this()
	{
		gbHandle_ = ((other.gbHandle_ != null) ? other.gbHandle_.Clone() : null);
		attributes_ = other.attributes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes Clone()
	{
		return new SavedAttributes(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedAttributes);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedAttributes other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GbHandle, other.GbHandle))
		{
			return false;
		}
		if (!attributes_.Equals(other.attributes_))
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
		if (gbHandle_ != null)
		{
			num ^= GbHandle.GetHashCode();
		}
		num ^= attributes_.GetHashCode();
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
		if (gbHandle_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(GbHandle);
		}
		attributes_.WriteTo(ref output, _repeated_attributes_codec);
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
		if (gbHandle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GbHandle);
		}
		num += attributes_.CalculateSize(_repeated_attributes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedAttributes other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gbHandle_ != null)
		{
			if (gbHandle_ == null)
			{
				GbHandle = new Handle();
			}
			GbHandle.MergeFrom(other.GbHandle);
		}
		attributes_.Add(other.attributes_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (gbHandle_ == null)
				{
					GbHandle = new Handle();
				}
				input.ReadMessage(GbHandle);
				break;
			case 18u:
				attributes_.AddEntriesFrom(ref input, _repeated_attributes_codec);
				break;
			}
		}
	}
}
