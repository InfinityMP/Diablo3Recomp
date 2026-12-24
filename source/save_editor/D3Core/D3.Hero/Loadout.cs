using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Loadout : IMessage<Loadout>, IMessage, IEquatable<Loadout>, IDeepCloneable<Loadout>, IBufferMessage
{
	private static readonly MessageParser<Loadout> _parser = new MessageParser<Loadout>(() => new Loadout());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EquippedItemsFieldNumber = 1;

	private static readonly FieldCodec<LoadoutItem> _repeated_equippedItems_codec = FieldCodec.ForMessage(10u, LoadoutItem.Parser);

	private readonly RepeatedField<LoadoutItem> equippedItems_ = new RepeatedField<LoadoutItem>();

	public const int ActiveSkillsFieldNumber = 2;

	private static readonly FieldCodec<SkillWithRune> _repeated_activeSkills_codec = FieldCodec.ForMessage(18u, SkillWithRune.Parser);

	private readonly RepeatedField<SkillWithRune> activeSkills_ = new RepeatedField<SkillWithRune>();

	public const int SnoTraitsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_snoTraits_codec = FieldCodec.ForSFixed32(29u);

	private readonly RepeatedField<int> snoTraits_ = new RepeatedField<int>();

	public const int GbidLegendaryPowersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_gbidLegendaryPowers_codec = FieldCodec.ForSFixed32(37u);

	private readonly RepeatedField<int> gbidLegendaryPowers_ = new RepeatedField<int>();

	public const int NameFieldNumber = 5;

	private static readonly string NameDefaultValue = "";

	private string name_;

	public const int TabIconFieldNumber = 6;

	private static readonly int TabIconDefaultValue = 0;

	private int tabIcon_;

	public const int EquippedPotionFieldNumber = 7;

	private LoadoutPotion equippedPotion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Loadout> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[17];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LoadoutItem> EquippedItems => equippedItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillWithRune> ActiveSkills => activeSkills_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SnoTraits => snoTraits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GbidLegendaryPowers => gbidLegendaryPowers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_ ?? NameDefaultValue;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => name_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TabIcon
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return tabIcon_;
			}
			return TabIconDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			tabIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTabIcon => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutPotion EquippedPotion
	{
		get
		{
			return equippedPotion_;
		}
		set
		{
			equippedPotion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Loadout()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Loadout(Loadout other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		equippedItems_ = other.equippedItems_.Clone();
		activeSkills_ = other.activeSkills_.Clone();
		snoTraits_ = other.snoTraits_.Clone();
		gbidLegendaryPowers_ = other.gbidLegendaryPowers_.Clone();
		name_ = other.name_;
		tabIcon_ = other.tabIcon_;
		equippedPotion_ = ((other.equippedPotion_ != null) ? other.equippedPotion_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Loadout Clone()
	{
		return new Loadout(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTabIcon()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Loadout);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Loadout other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!equippedItems_.Equals(other.equippedItems_))
		{
			return false;
		}
		if (!activeSkills_.Equals(other.activeSkills_))
		{
			return false;
		}
		if (!snoTraits_.Equals(other.snoTraits_))
		{
			return false;
		}
		if (!gbidLegendaryPowers_.Equals(other.gbidLegendaryPowers_))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (TabIcon != other.TabIcon)
		{
			return false;
		}
		if (!object.Equals(EquippedPotion, other.EquippedPotion))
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
		num ^= equippedItems_.GetHashCode();
		num ^= activeSkills_.GetHashCode();
		num ^= snoTraits_.GetHashCode();
		num ^= gbidLegendaryPowers_.GetHashCode();
		if (HasName)
		{
			num ^= Name.GetHashCode();
		}
		if (HasTabIcon)
		{
			num ^= TabIcon.GetHashCode();
		}
		if (equippedPotion_ != null)
		{
			num ^= EquippedPotion.GetHashCode();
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
		equippedItems_.WriteTo(ref output, _repeated_equippedItems_codec);
		activeSkills_.WriteTo(ref output, _repeated_activeSkills_codec);
		snoTraits_.WriteTo(ref output, _repeated_snoTraits_codec);
		gbidLegendaryPowers_.WriteTo(ref output, _repeated_gbidLegendaryPowers_codec);
		if (HasName)
		{
			output.WriteRawTag(42);
			output.WriteString(Name);
		}
		if (HasTabIcon)
		{
			output.WriteRawTag(48);
			output.WriteSInt32(TabIcon);
		}
		if (equippedPotion_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(EquippedPotion);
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
		num += equippedItems_.CalculateSize(_repeated_equippedItems_codec);
		num += activeSkills_.CalculateSize(_repeated_activeSkills_codec);
		num += snoTraits_.CalculateSize(_repeated_snoTraits_codec);
		num += gbidLegendaryPowers_.CalculateSize(_repeated_gbidLegendaryPowers_codec);
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasTabIcon)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(TabIcon);
		}
		if (equippedPotion_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EquippedPotion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Loadout other)
	{
		if (other == null)
		{
			return;
		}
		equippedItems_.Add(other.equippedItems_);
		activeSkills_.Add(other.activeSkills_);
		snoTraits_.Add(other.snoTraits_);
		gbidLegendaryPowers_.Add(other.gbidLegendaryPowers_);
		if (other.HasName)
		{
			Name = other.Name;
		}
		if (other.HasTabIcon)
		{
			TabIcon = other.TabIcon;
		}
		if (other.equippedPotion_ != null)
		{
			if (equippedPotion_ == null)
			{
				EquippedPotion = new LoadoutPotion();
			}
			EquippedPotion.MergeFrom(other.EquippedPotion);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				equippedItems_.AddEntriesFrom(ref input, _repeated_equippedItems_codec);
				break;
			case 18u:
				activeSkills_.AddEntriesFrom(ref input, _repeated_activeSkills_codec);
				break;
			case 26u:
			case 29u:
				snoTraits_.AddEntriesFrom(ref input, _repeated_snoTraits_codec);
				break;
			case 34u:
			case 37u:
				gbidLegendaryPowers_.AddEntriesFrom(ref input, _repeated_gbidLegendaryPowers_codec);
				break;
			case 42u:
				Name = input.ReadString();
				break;
			case 48u:
				TabIcon = input.ReadSInt32();
				break;
			case 58u:
				if (equippedPotion_ == null)
				{
					EquippedPotion = new LoadoutPotion();
				}
				input.ReadMessage(EquippedPotion);
				break;
			}
		}
	}
}
