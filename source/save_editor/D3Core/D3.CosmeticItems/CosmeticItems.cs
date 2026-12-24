using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.CosmeticItems;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CosmeticItems : IMessage<CosmeticItems>, IMessage, IEquatable<CosmeticItems>, IDeepCloneable<CosmeticItems>, IBufferMessage
{
	private static readonly MessageParser<CosmeticItems> _parser = new MessageParser<CosmeticItems>(() => new CosmeticItems());

	private UnknownFieldSet _unknownFields;

	public const int CosmeticItems_FieldNumber = 1;

	private static readonly FieldCodec<CosmeticItem> _repeated_cosmeticItems_codec = FieldCodec.ForMessage(10u, CosmeticItem.Parser);

	private readonly RepeatedField<CosmeticItem> cosmeticItems_ = new RepeatedField<CosmeticItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CosmeticItems> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CosmeticItemsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CosmeticItem> CosmeticItems_ => cosmeticItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItems()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItems(CosmeticItems other)
		: this()
	{
		cosmeticItems_ = other.cosmeticItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItems Clone()
	{
		return new CosmeticItems(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CosmeticItems);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CosmeticItems other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!cosmeticItems_.Equals(other.cosmeticItems_))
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
		num ^= cosmeticItems_.GetHashCode();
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
		cosmeticItems_.WriteTo(ref output, _repeated_cosmeticItems_codec);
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
		num += cosmeticItems_.CalculateSize(_repeated_cosmeticItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CosmeticItems other)
	{
		if (other != null)
		{
			cosmeticItems_.Add(other.cosmeticItems_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				cosmeticItems_.AddEntriesFrom(ref input, _repeated_cosmeticItems_codec);
			}
		}
	}
}
