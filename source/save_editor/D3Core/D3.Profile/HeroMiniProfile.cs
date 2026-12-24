using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Hero;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HeroMiniProfile : IMessage<HeroMiniProfile>, IMessage, IEquatable<HeroMiniProfile>, IDeepCloneable<HeroMiniProfile>, IBufferMessage
{
	private static readonly MessageParser<HeroMiniProfile> _parser = new MessageParser<HeroMiniProfile>(() => new HeroMiniProfile());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HeroIdFieldNumber = 1;

	private static readonly uint HeroIdDefaultValue = 0u;

	private uint heroId_;

	public const int HeroNameFieldNumber = 2;

	private static readonly string HeroNameDefaultValue = "";

	private string heroName_;

	public const int HeroGbidClassFieldNumber = 3;

	private static readonly int HeroGbidClassDefaultValue = 0;

	private int heroGbidClass_;

	public const int HeroFlagsFieldNumber = 4;

	private static readonly uint HeroFlagsDefaultValue = 0u;

	private uint heroFlags_;

	public const int HeroLevelFieldNumber = 5;

	private static readonly uint HeroLevelDefaultValue = 0u;

	private uint heroLevel_;

	public const int HeroVisualEquipmentFieldNumber = 6;

	private VisualEquipment heroVisualEquipment_;

	public const int HeroFlags2FieldNumber = 7;

	private static readonly uint HeroFlags2DefaultValue = 0u;

	private uint heroFlags2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HeroMiniProfile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[10];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HeroId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return heroId_;
			}
			return HeroIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			heroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HeroName
	{
		get
		{
			return heroName_ ?? HeroNameDefaultValue;
		}
		set
		{
			heroName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroName => heroName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeroGbidClass
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return heroGbidClass_;
			}
			return HeroGbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			heroGbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroGbidClass => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HeroFlags
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return heroFlags_;
			}
			return HeroFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			heroFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroFlags => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HeroLevel
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return heroLevel_;
			}
			return HeroLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			heroLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroLevel => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisualEquipment HeroVisualEquipment
	{
		get
		{
			return heroVisualEquipment_;
		}
		set
		{
			heroVisualEquipment_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HeroFlags2
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return heroFlags2_;
			}
			return HeroFlags2DefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			heroFlags2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeroFlags2 => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroMiniProfile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroMiniProfile(HeroMiniProfile other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		heroId_ = other.heroId_;
		heroName_ = other.heroName_;
		heroGbidClass_ = other.heroGbidClass_;
		heroFlags_ = other.heroFlags_;
		heroLevel_ = other.heroLevel_;
		heroVisualEquipment_ = ((other.heroVisualEquipment_ != null) ? other.heroVisualEquipment_.Clone() : null);
		heroFlags2_ = other.heroFlags2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroMiniProfile Clone()
	{
		return new HeroMiniProfile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroName()
	{
		heroName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroGbidClass()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroFlags()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroLevel()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeroFlags2()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HeroMiniProfile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HeroMiniProfile other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HeroId != other.HeroId)
		{
			return false;
		}
		if (HeroName != other.HeroName)
		{
			return false;
		}
		if (HeroGbidClass != other.HeroGbidClass)
		{
			return false;
		}
		if (HeroFlags != other.HeroFlags)
		{
			return false;
		}
		if (HeroLevel != other.HeroLevel)
		{
			return false;
		}
		if (!object.Equals(HeroVisualEquipment, other.HeroVisualEquipment))
		{
			return false;
		}
		if (HeroFlags2 != other.HeroFlags2)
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
		if (HasHeroId)
		{
			num ^= HeroId.GetHashCode();
		}
		if (HasHeroName)
		{
			num ^= HeroName.GetHashCode();
		}
		if (HasHeroGbidClass)
		{
			num ^= HeroGbidClass.GetHashCode();
		}
		if (HasHeroFlags)
		{
			num ^= HeroFlags.GetHashCode();
		}
		if (HasHeroLevel)
		{
			num ^= HeroLevel.GetHashCode();
		}
		if (heroVisualEquipment_ != null)
		{
			num ^= HeroVisualEquipment.GetHashCode();
		}
		if (HasHeroFlags2)
		{
			num ^= HeroFlags2.GetHashCode();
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
		if (HasHeroId)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(HeroId);
		}
		if (HasHeroName)
		{
			output.WriteRawTag(18);
			output.WriteString(HeroName);
		}
		if (HasHeroGbidClass)
		{
			output.WriteRawTag(29);
			output.WriteSFixed32(HeroGbidClass);
		}
		if (HasHeroFlags)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(HeroFlags);
		}
		if (HasHeroLevel)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(HeroLevel);
		}
		if (heroVisualEquipment_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(HeroVisualEquipment);
		}
		if (HasHeroFlags2)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(HeroFlags2);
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
		if (HasHeroId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HeroId);
		}
		if (HasHeroName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroName);
		}
		if (HasHeroGbidClass)
		{
			num += 5;
		}
		if (HasHeroFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HeroFlags);
		}
		if (HasHeroLevel)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HeroLevel);
		}
		if (heroVisualEquipment_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HeroVisualEquipment);
		}
		if (HasHeroFlags2)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HeroFlags2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HeroMiniProfile other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasHeroId)
		{
			HeroId = other.HeroId;
		}
		if (other.HasHeroName)
		{
			HeroName = other.HeroName;
		}
		if (other.HasHeroGbidClass)
		{
			HeroGbidClass = other.HeroGbidClass;
		}
		if (other.HasHeroFlags)
		{
			HeroFlags = other.HeroFlags;
		}
		if (other.HasHeroLevel)
		{
			HeroLevel = other.HeroLevel;
		}
		if (other.heroVisualEquipment_ != null)
		{
			if (heroVisualEquipment_ == null)
			{
				HeroVisualEquipment = new VisualEquipment();
			}
			HeroVisualEquipment.MergeFrom(other.HeroVisualEquipment);
		}
		if (other.HasHeroFlags2)
		{
			HeroFlags2 = other.HeroFlags2;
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
			case 8u:
				HeroId = input.ReadUInt32();
				break;
			case 18u:
				HeroName = input.ReadString();
				break;
			case 29u:
				HeroGbidClass = input.ReadSFixed32();
				break;
			case 32u:
				HeroFlags = input.ReadUInt32();
				break;
			case 40u:
				HeroLevel = input.ReadUInt32();
				break;
			case 50u:
				if (heroVisualEquipment_ == null)
				{
					HeroVisualEquipment = new VisualEquipment();
				}
				input.ReadMessage(HeroVisualEquipment);
				break;
			case 56u:
				HeroFlags2 = input.ReadUInt32();
				break;
			}
		}
	}
}
