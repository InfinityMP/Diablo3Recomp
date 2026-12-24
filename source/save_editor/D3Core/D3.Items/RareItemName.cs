using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class RareItemName : IMessage<RareItemName>, IMessage, IEquatable<RareItemName>, IDeepCloneable<RareItemName>, IBufferMessage
{
	private static readonly MessageParser<RareItemName> _parser = new MessageParser<RareItemName>(() => new RareItemName());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemNameIsPrefixFieldNumber = 1;

	private static readonly bool ItemNameIsPrefixDefaultValue = false;

	private bool itemNameIsPrefix_;

	public const int SnoAffixStringListFieldNumber = 2;

	private static readonly int SnoAffixStringListDefaultValue = -1;

	private int snoAffixStringList_;

	public const int AffixStringListIndexFieldNumber = 3;

	private static readonly int AffixStringListIndexDefaultValue = -1;

	private int affixStringListIndex_;

	public const int ItemStringListIndexFieldNumber = 4;

	private static readonly int ItemStringListIndexDefaultValue = -1;

	private int itemStringListIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RareItemName> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ItemNameIsPrefix
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return itemNameIsPrefix_;
			}
			return ItemNameIsPrefixDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			itemNameIsPrefix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemNameIsPrefix => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoAffixStringList
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return snoAffixStringList_;
			}
			return SnoAffixStringListDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			snoAffixStringList_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoAffixStringList => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AffixStringListIndex
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return affixStringListIndex_;
			}
			return AffixStringListIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			affixStringListIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAffixStringListIndex => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemStringListIndex
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return itemStringListIndex_;
			}
			return ItemStringListIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			itemStringListIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemStringListIndex => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RareItemName()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RareItemName(RareItemName other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		itemNameIsPrefix_ = other.itemNameIsPrefix_;
		snoAffixStringList_ = other.snoAffixStringList_;
		affixStringListIndex_ = other.affixStringListIndex_;
		itemStringListIndex_ = other.itemStringListIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RareItemName Clone()
	{
		return new RareItemName(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemNameIsPrefix()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoAffixStringList()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAffixStringListIndex()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemStringListIndex()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RareItemName);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RareItemName other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemNameIsPrefix != other.ItemNameIsPrefix)
		{
			return false;
		}
		if (SnoAffixStringList != other.SnoAffixStringList)
		{
			return false;
		}
		if (AffixStringListIndex != other.AffixStringListIndex)
		{
			return false;
		}
		if (ItemStringListIndex != other.ItemStringListIndex)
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
		if (HasItemNameIsPrefix)
		{
			num ^= ItemNameIsPrefix.GetHashCode();
		}
		if (HasSnoAffixStringList)
		{
			num ^= SnoAffixStringList.GetHashCode();
		}
		if (HasAffixStringListIndex)
		{
			num ^= AffixStringListIndex.GetHashCode();
		}
		if (HasItemStringListIndex)
		{
			num ^= ItemStringListIndex.GetHashCode();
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
		if (HasItemNameIsPrefix)
		{
			output.WriteRawTag(8);
			output.WriteBool(ItemNameIsPrefix);
		}
		if (HasSnoAffixStringList)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(SnoAffixStringList);
		}
		if (HasAffixStringListIndex)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(AffixStringListIndex);
		}
		if (HasItemStringListIndex)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(ItemStringListIndex);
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
		if (HasItemNameIsPrefix)
		{
			num += 2;
		}
		if (HasSnoAffixStringList)
		{
			num += 5;
		}
		if (HasAffixStringListIndex)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(AffixStringListIndex);
		}
		if (HasItemStringListIndex)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemStringListIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RareItemName other)
	{
		if (other != null)
		{
			if (other.HasItemNameIsPrefix)
			{
				ItemNameIsPrefix = other.ItemNameIsPrefix;
			}
			if (other.HasSnoAffixStringList)
			{
				SnoAffixStringList = other.SnoAffixStringList;
			}
			if (other.HasAffixStringListIndex)
			{
				AffixStringListIndex = other.AffixStringListIndex;
			}
			if (other.HasItemStringListIndex)
			{
				ItemStringListIndex = other.ItemStringListIndex;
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
				ItemNameIsPrefix = input.ReadBool();
				break;
			case 21u:
				SnoAffixStringList = input.ReadSFixed32();
				break;
			case 24u:
				AffixStringListIndex = input.ReadSInt32();
				break;
			case 32u:
				ItemStringListIndex = input.ReadSInt32();
				break;
			}
		}
	}
}
