using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class LoadoutPotion : IMessage<LoadoutPotion>, IMessage, IEquatable<LoadoutPotion>, IDeepCloneable<LoadoutPotion>, IBufferMessage
{
	private static readonly MessageParser<LoadoutPotion> _parser = new MessageParser<LoadoutPotion>(() => new LoadoutPotion());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemIdLowFieldNumber = 1;

	private static readonly long ItemIdLowDefaultValue = 0L;

	private long itemIdLow_;

	public const int GbidPotionFieldNumber = 2;

	private static readonly int GbidPotionDefaultValue = 0;

	private int gbidPotion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LoadoutPotion> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[16];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemIdLow
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return itemIdLow_;
			}
			return ItemIdLowDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			itemIdLow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemIdLow => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GbidPotion
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return gbidPotion_;
			}
			return GbidPotionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gbidPotion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidPotion => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutPotion()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutPotion(LoadoutPotion other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		itemIdLow_ = other.itemIdLow_;
		gbidPotion_ = other.gbidPotion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutPotion Clone()
	{
		return new LoadoutPotion(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemIdLow()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidPotion()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoadoutPotion);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoadoutPotion other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemIdLow != other.ItemIdLow)
		{
			return false;
		}
		if (GbidPotion != other.GbidPotion)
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
		if (HasItemIdLow)
		{
			num ^= ItemIdLow.GetHashCode();
		}
		if (HasGbidPotion)
		{
			num ^= GbidPotion.GetHashCode();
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
		if (HasItemIdLow)
		{
			output.WriteRawTag(9);
			output.WriteSFixed64(ItemIdLow);
		}
		if (HasGbidPotion)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(GbidPotion);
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
		if (HasItemIdLow)
		{
			num += 9;
		}
		if (HasGbidPotion)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoadoutPotion other)
	{
		if (other != null)
		{
			if (other.HasItemIdLow)
			{
				ItemIdLow = other.ItemIdLow;
			}
			if (other.HasGbidPotion)
			{
				GbidPotion = other.GbidPotion;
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
			case 9u:
				ItemIdLow = input.ReadSFixed64();
				break;
			case 21u:
				GbidPotion = input.ReadSFixed32();
				break;
			}
		}
	}
}
