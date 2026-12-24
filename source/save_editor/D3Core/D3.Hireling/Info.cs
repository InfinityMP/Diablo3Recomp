using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hireling;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Info : IMessage<Info>, IMessage, IEquatable<Info>, IDeepCloneable<Info>, IBufferMessage
{
	private static readonly MessageParser<Info> _parser = new MessageParser<Info>(() => new Info());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HirelingClassFieldNumber = 1;

	private static readonly int HirelingClassDefaultValue = 0;

	private int hirelingClass_;

	public const int GbidNameFieldNumber = 2;

	private static readonly int GbidNameDefaultValue = -1;

	private int gbidName_;

	public const int LevelDeprecatedFieldNumber = 3;

	private static readonly int LevelDeprecatedDefaultValue = 0;

	private int levelDeprecated_;

	public const int AttributeExperienceNextDeprecatedFieldNumber = 4;

	private static readonly uint AttributeExperienceNextDeprecatedDefaultValue = 0u;

	private uint attributeExperienceNextDeprecated_;

	public const int PowerKeyParamsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_powerKeyParams_codec = FieldCodec.ForSInt32(40u);

	private readonly RepeatedField<int> powerKeyParams_ = new RepeatedField<int>();

	public const int DeadFieldNumber = 6;

	private static readonly bool DeadDefaultValue = false;

	private bool dead_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Info> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HirelingReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HirelingClass
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return hirelingClass_;
			}
			return HirelingClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			hirelingClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHirelingClass => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GbidName
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return gbidName_;
			}
			return GbidNameDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gbidName_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidName => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelDeprecated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return levelDeprecated_;
			}
			return LevelDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			levelDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLevelDeprecated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AttributeExperienceNextDeprecated
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return attributeExperienceNextDeprecated_;
			}
			return AttributeExperienceNextDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			attributeExperienceNextDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAttributeExperienceNextDeprecated => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PowerKeyParams => powerKeyParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Dead
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return dead_;
			}
			return DeadDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			dead_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDead => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Info()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Info(Info other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		hirelingClass_ = other.hirelingClass_;
		gbidName_ = other.gbidName_;
		levelDeprecated_ = other.levelDeprecated_;
		attributeExperienceNextDeprecated_ = other.attributeExperienceNextDeprecated_;
		powerKeyParams_ = other.powerKeyParams_.Clone();
		dead_ = other.dead_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Info Clone()
	{
		return new Info(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHirelingClass()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidName()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLevelDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAttributeExperienceNextDeprecated()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDead()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Info);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Info other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HirelingClass != other.HirelingClass)
		{
			return false;
		}
		if (GbidName != other.GbidName)
		{
			return false;
		}
		if (LevelDeprecated != other.LevelDeprecated)
		{
			return false;
		}
		if (AttributeExperienceNextDeprecated != other.AttributeExperienceNextDeprecated)
		{
			return false;
		}
		if (!powerKeyParams_.Equals(other.powerKeyParams_))
		{
			return false;
		}
		if (Dead != other.Dead)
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
		if (HasHirelingClass)
		{
			num ^= HirelingClass.GetHashCode();
		}
		if (HasGbidName)
		{
			num ^= GbidName.GetHashCode();
		}
		if (HasLevelDeprecated)
		{
			num ^= LevelDeprecated.GetHashCode();
		}
		if (HasAttributeExperienceNextDeprecated)
		{
			num ^= AttributeExperienceNextDeprecated.GetHashCode();
		}
		num ^= powerKeyParams_.GetHashCode();
		if (HasDead)
		{
			num ^= Dead.GetHashCode();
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
		if (HasHirelingClass)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(HirelingClass);
		}
		if (HasGbidName)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(GbidName);
		}
		if (HasLevelDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(LevelDeprecated);
		}
		if (HasAttributeExperienceNextDeprecated)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(AttributeExperienceNextDeprecated);
		}
		powerKeyParams_.WriteTo(ref output, _repeated_powerKeyParams_codec);
		if (HasDead)
		{
			output.WriteRawTag(48);
			output.WriteBool(Dead);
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
		if (HasHirelingClass)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HirelingClass);
		}
		if (HasGbidName)
		{
			num += 5;
		}
		if (HasLevelDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LevelDeprecated);
		}
		if (HasAttributeExperienceNextDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AttributeExperienceNextDeprecated);
		}
		num += powerKeyParams_.CalculateSize(_repeated_powerKeyParams_codec);
		if (HasDead)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Info other)
	{
		if (other != null)
		{
			if (other.HasHirelingClass)
			{
				HirelingClass = other.HirelingClass;
			}
			if (other.HasGbidName)
			{
				GbidName = other.GbidName;
			}
			if (other.HasLevelDeprecated)
			{
				LevelDeprecated = other.LevelDeprecated;
			}
			if (other.HasAttributeExperienceNextDeprecated)
			{
				AttributeExperienceNextDeprecated = other.AttributeExperienceNextDeprecated;
			}
			powerKeyParams_.Add(other.powerKeyParams_);
			if (other.HasDead)
			{
				Dead = other.Dead;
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
				HirelingClass = input.ReadSInt32();
				break;
			case 21u:
				GbidName = input.ReadSFixed32();
				break;
			case 24u:
				LevelDeprecated = input.ReadSInt32();
				break;
			case 32u:
				AttributeExperienceNextDeprecated = input.ReadUInt32();
				break;
			case 40u:
			case 42u:
				powerKeyParams_.AddEntriesFrom(ref input, _repeated_powerKeyParams_codec);
				break;
			case 48u:
				Dead = input.ReadBool();
				break;
			}
		}
	}
}
