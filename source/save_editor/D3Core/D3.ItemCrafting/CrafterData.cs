using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.ItemCrafting;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CrafterData : IMessage<CrafterData>, IMessage, IEquatable<CrafterData>, IDeepCloneable<CrafterData>, IBufferMessage
{
	private static readonly MessageParser<CrafterData> _parser = new MessageParser<CrafterData>(() => new CrafterData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RecipesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_recipes_codec = FieldCodec.ForSFixed32(13u);

	private readonly RepeatedField<int> recipes_ = new RepeatedField<int>();

	public const int DeprecatedAvailableEnchantsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_deprecatedAvailableEnchants_codec = FieldCodec.ForSFixed32(21u);

	private readonly RepeatedField<int> deprecatedAvailableEnchants_ = new RepeatedField<int>();

	public const int LevelFieldNumber = 3;

	private static readonly int LevelDefaultValue = 0;

	private int level_;

	public const int CooldownEndFieldNumber = 4;

	private static readonly long CooldownEndDefaultValue = 0L;

	private long cooldownEnd_;

	public const int RecipesBitfieldFieldNumber = 5;

	private static readonly ByteString RecipesBitfieldDefaultValue = ByteString.Empty;

	private ByteString recipesBitfield_;

	public const int BitfieldLeadingNullBytesFieldNumber = 6;

	private static readonly int BitfieldLeadingNullBytesDefaultValue = 0;

	private int bitfieldLeadingNullBytes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CrafterData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemCraftingReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Recipes => recipes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DeprecatedAvailableEnchants => deprecatedAvailableEnchants_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return level_;
			}
			return LevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLevel => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CooldownEnd
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return cooldownEnd_;
			}
			return CooldownEndDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			cooldownEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCooldownEnd => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString RecipesBitfield
	{
		get
		{
			return recipesBitfield_ ?? RecipesBitfieldDefaultValue;
		}
		set
		{
			recipesBitfield_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRecipesBitfield => recipesBitfield_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BitfieldLeadingNullBytes
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return bitfieldLeadingNullBytes_;
			}
			return BitfieldLeadingNullBytesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			bitfieldLeadingNullBytes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBitfieldLeadingNullBytes => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterData(CrafterData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		recipes_ = other.recipes_.Clone();
		deprecatedAvailableEnchants_ = other.deprecatedAvailableEnchants_.Clone();
		level_ = other.level_;
		cooldownEnd_ = other.cooldownEnd_;
		recipesBitfield_ = other.recipesBitfield_;
		bitfieldLeadingNullBytes_ = other.bitfieldLeadingNullBytes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterData Clone()
	{
		return new CrafterData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLevel()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCooldownEnd()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRecipesBitfield()
	{
		recipesBitfield_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBitfieldLeadingNullBytes()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CrafterData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CrafterData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!recipes_.Equals(other.recipes_))
		{
			return false;
		}
		if (!deprecatedAvailableEnchants_.Equals(other.deprecatedAvailableEnchants_))
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (CooldownEnd != other.CooldownEnd)
		{
			return false;
		}
		if (RecipesBitfield != other.RecipesBitfield)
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
		num ^= recipes_.GetHashCode();
		num ^= deprecatedAvailableEnchants_.GetHashCode();
		if (HasLevel)
		{
			num ^= Level.GetHashCode();
		}
		if (HasCooldownEnd)
		{
			num ^= CooldownEnd.GetHashCode();
		}
		if (HasRecipesBitfield)
		{
			num ^= RecipesBitfield.GetHashCode();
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
		recipes_.WriteTo(ref output, _repeated_recipes_codec);
		deprecatedAvailableEnchants_.WriteTo(ref output, _repeated_deprecatedAvailableEnchants_codec);
		if (HasLevel)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Level);
		}
		if (HasCooldownEnd)
		{
			output.WriteRawTag(33);
			output.WriteSFixed64(CooldownEnd);
		}
		if (HasRecipesBitfield)
		{
			output.WriteRawTag(42);
			output.WriteBytes(RecipesBitfield);
		}
		if (HasBitfieldLeadingNullBytes)
		{
			output.WriteRawTag(48);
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
		num += recipes_.CalculateSize(_repeated_recipes_codec);
		num += deprecatedAvailableEnchants_.CalculateSize(_repeated_deprecatedAvailableEnchants_codec);
		if (HasLevel)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HasCooldownEnd)
		{
			num += 9;
		}
		if (HasRecipesBitfield)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(RecipesBitfield);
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
	public void MergeFrom(CrafterData other)
	{
		if (other != null)
		{
			recipes_.Add(other.recipes_);
			deprecatedAvailableEnchants_.Add(other.deprecatedAvailableEnchants_);
			if (other.HasLevel)
			{
				Level = other.Level;
			}
			if (other.HasCooldownEnd)
			{
				CooldownEnd = other.CooldownEnd;
			}
			if (other.HasRecipesBitfield)
			{
				RecipesBitfield = other.RecipesBitfield;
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
				recipes_.AddEntriesFrom(ref input, _repeated_recipes_codec);
				break;
			case 18u:
			case 21u:
				deprecatedAvailableEnchants_.AddEntriesFrom(ref input, _repeated_deprecatedAvailableEnchants_codec);
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 33u:
				CooldownEnd = input.ReadSFixed64();
				break;
			case 42u:
				RecipesBitfield = input.ReadBytes();
				break;
			case 48u:
				BitfieldLeadingNullBytes = input.ReadInt32();
				break;
			}
		}
	}
}
