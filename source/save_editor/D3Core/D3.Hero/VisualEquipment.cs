using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class VisualEquipment : IMessage<VisualEquipment>, IMessage, IEquatable<VisualEquipment>, IDeepCloneable<VisualEquipment>, IBufferMessage
{
	private static readonly MessageParser<VisualEquipment> _parser = new MessageParser<VisualEquipment>(() => new VisualEquipment());

	private UnknownFieldSet _unknownFields;

	public const int VisualItemFieldNumber = 1;

	private static readonly FieldCodec<VisualItem> _repeated_visualItem_codec = FieldCodec.ForMessage(10u, D3.Hero.VisualItem.Parser);

	private readonly RepeatedField<VisualItem> visualItem_ = new RepeatedField<VisualItem>();

	public const int CosmeticItemFieldNumber = 2;

	private static readonly FieldCodec<VisualCosmeticItem> _repeated_cosmeticItem_codec = FieldCodec.ForMessage(18u, VisualCosmeticItem.Parser);

	private readonly RepeatedField<VisualCosmeticItem> cosmeticItem_ = new RepeatedField<VisualCosmeticItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VisualEquipment> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<VisualItem> VisualItem => visualItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<VisualCosmeticItem> CosmeticItem => cosmeticItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualEquipment()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualEquipment(VisualEquipment other)
		: this()
	{
		visualItem_ = other.visualItem_.Clone();
		cosmeticItem_ = other.cosmeticItem_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualEquipment Clone()
	{
		return new VisualEquipment(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisualEquipment);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisualEquipment other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!visualItem_.Equals(other.visualItem_))
		{
			return false;
		}
		if (!cosmeticItem_.Equals(other.cosmeticItem_))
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
		num ^= visualItem_.GetHashCode();
		num ^= cosmeticItem_.GetHashCode();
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
		visualItem_.WriteTo(ref output, _repeated_visualItem_codec);
		cosmeticItem_.WriteTo(ref output, _repeated_cosmeticItem_codec);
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
		num += visualItem_.CalculateSize(_repeated_visualItem_codec);
		num += cosmeticItem_.CalculateSize(_repeated_cosmeticItem_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisualEquipment other)
	{
		if (other != null)
		{
			visualItem_.Add(other.visualItem_);
			cosmeticItem_.Add(other.cosmeticItem_);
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
				visualItem_.AddEntriesFrom(ref input, _repeated_visualItem_codec);
				break;
			case 18u:
				cosmeticItem_.AddEntriesFrom(ref input, _repeated_cosmeticItem_codec);
				break;
			}
		}
	}
}
