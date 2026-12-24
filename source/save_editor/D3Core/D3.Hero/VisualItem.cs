using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class VisualItem : IMessage<VisualItem>, IMessage, IEquatable<VisualItem>, IDeepCloneable<VisualItem>, IBufferMessage
{
	private static readonly MessageParser<VisualItem> _parser = new MessageParser<VisualItem>(() => new VisualItem());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GbidFieldNumber = 1;

	private static readonly int GbidDefaultValue = -1;

	private int gbid_;

	public const int DyeTypeFieldNumber = 2;

	private static readonly int DyeTypeDefaultValue = 0;

	private int dyeType_;

	public const int ItemEffectTypeFieldNumber = 3;

	private static readonly int ItemEffectTypeDefaultValue = 0;

	private int itemEffectType_;

	public const int EffectLevelFieldNumber = 4;

	private static readonly int EffectLevelDefaultValue = -1;

	private int effectLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VisualItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Gbid
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbid_;
			}
			return GbidDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbid => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DyeType
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return dyeType_;
			}
			return DyeTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			dyeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDyeType => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemEffectType
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return itemEffectType_;
			}
			return ItemEffectTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			itemEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemEffectType => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectLevel
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return effectLevel_;
			}
			return EffectLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			effectLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEffectLevel => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualItem(VisualItem other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gbid_ = other.gbid_;
		dyeType_ = other.dyeType_;
		itemEffectType_ = other.itemEffectType_;
		effectLevel_ = other.effectLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualItem Clone()
	{
		return new VisualItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbid()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDyeType()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemEffectType()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEffectLevel()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisualItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisualItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Gbid != other.Gbid)
		{
			return false;
		}
		if (DyeType != other.DyeType)
		{
			return false;
		}
		if (ItemEffectType != other.ItemEffectType)
		{
			return false;
		}
		if (EffectLevel != other.EffectLevel)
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
		if (HasGbid)
		{
			num ^= Gbid.GetHashCode();
		}
		if (HasDyeType)
		{
			num ^= DyeType.GetHashCode();
		}
		if (HasItemEffectType)
		{
			num ^= ItemEffectType.GetHashCode();
		}
		if (HasEffectLevel)
		{
			num ^= EffectLevel.GetHashCode();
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
		if (HasGbid)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(Gbid);
		}
		if (HasDyeType)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(DyeType);
		}
		if (HasItemEffectType)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(ItemEffectType);
		}
		if (HasEffectLevel)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(EffectLevel);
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
		if (HasGbid)
		{
			num += 5;
		}
		if (HasDyeType)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(DyeType);
		}
		if (HasItemEffectType)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemEffectType);
		}
		if (HasEffectLevel)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(EffectLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisualItem other)
	{
		if (other != null)
		{
			if (other.HasGbid)
			{
				Gbid = other.Gbid;
			}
			if (other.HasDyeType)
			{
				DyeType = other.DyeType;
			}
			if (other.HasItemEffectType)
			{
				ItemEffectType = other.ItemEffectType;
			}
			if (other.HasEffectLevel)
			{
				EffectLevel = other.EffectLevel;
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
			case 13u:
				Gbid = input.ReadSFixed32();
				break;
			case 16u:
				DyeType = input.ReadSInt32();
				break;
			case 24u:
				ItemEffectType = input.ReadSInt32();
				break;
			case 32u:
				EffectLevel = input.ReadSInt32();
				break;
			}
		}
	}
}
