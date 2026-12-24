using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.GameBalance;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.CosmeticItems;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CosmeticItemSavedData : IMessage<CosmeticItemSavedData>, IMessage, IEquatable<CosmeticItemSavedData>, IDeepCloneable<CosmeticItemSavedData>, IBufferMessage
{
	private static readonly MessageParser<CosmeticItemSavedData> _parser = new MessageParser<CosmeticItemSavedData>(() => new CosmeticItemSavedData());

	private UnknownFieldSet _unknownFields;

	public const int CosmeticItemsFieldNumber = 1;

	private BitPackedGbidArray cosmeticItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CosmeticItemSavedData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CosmeticItemsReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray CosmeticItems
	{
		get
		{
			return cosmeticItems_;
		}
		set
		{
			cosmeticItems_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItemSavedData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItemSavedData(CosmeticItemSavedData other)
		: this()
	{
		cosmeticItems_ = ((other.cosmeticItems_ != null) ? other.cosmeticItems_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItemSavedData Clone()
	{
		return new CosmeticItemSavedData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CosmeticItemSavedData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CosmeticItemSavedData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CosmeticItems, other.CosmeticItems))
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
		if (cosmeticItems_ != null)
		{
			num ^= CosmeticItems.GetHashCode();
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
		if (cosmeticItems_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(CosmeticItems);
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
		if (cosmeticItems_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CosmeticItems);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CosmeticItemSavedData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.cosmeticItems_ != null)
		{
			if (cosmeticItems_ == null)
			{
				CosmeticItems = new BitPackedGbidArray();
			}
			CosmeticItems.MergeFrom(other.CosmeticItems);
		}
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (cosmeticItems_ == null)
			{
				CosmeticItems = new BitPackedGbidArray();
			}
			input.ReadMessage(CosmeticItems);
		}
	}
}
