using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class HeroCreateParams : IMessage<HeroCreateParams>, IMessage, IEquatable<HeroCreateParams>, IDeepCloneable<HeroCreateParams>, IBufferMessage
{
	private static readonly MessageParser<HeroCreateParams> _parser = new MessageParser<HeroCreateParams>(() => new HeroCreateParams());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NameFieldNumber = 1;

	private static readonly string NameDefaultValue = "";

	private string name_;

	public const int GbidClassFieldNumber = 2;

	private static readonly int GbidClassDefaultValue = -1;

	private int gbidClass_;

	public const int IsHardcoreFieldNumber = 3;

	private static readonly bool IsHardcoreDefaultValue = false;

	private bool isHardcore_;

	public const int IsFemaleFieldNumber = 4;

	private static readonly bool IsFemaleDefaultValue = false;

	private bool isFemale_;

	public const int IsSeasonFieldNumber = 5;

	private static readonly bool IsSeasonDefaultValue = false;

	private bool isSeason_;

	public const int IsSoloFieldNumber = 6;

	private static readonly bool IsSoloDefaultValue = false;

	private bool isSolo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HeroCreateParams> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[10];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int GbidClass
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbidClass_;
			}
			return GbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidClass => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHardcore
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return isHardcore_;
			}
			return IsHardcoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			isHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsHardcore => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFemale
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return isFemale_;
			}
			return IsFemaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			isFemale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsFemale => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSeason
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return isSeason_;
			}
			return IsSeasonDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			isSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsSeason => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSolo
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return isSolo_;
			}
			return IsSoloDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			isSolo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsSolo => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroCreateParams()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroCreateParams(HeroCreateParams other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		name_ = other.name_;
		gbidClass_ = other.gbidClass_;
		isHardcore_ = other.isHardcore_;
		isFemale_ = other.isFemale_;
		isSeason_ = other.isSeason_;
		isSolo_ = other.isSolo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroCreateParams Clone()
	{
		return new HeroCreateParams(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidClass()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsHardcore()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsFemale()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsSeason()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsSolo()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HeroCreateParams);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HeroCreateParams other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (GbidClass != other.GbidClass)
		{
			return false;
		}
		if (IsHardcore != other.IsHardcore)
		{
			return false;
		}
		if (IsFemale != other.IsFemale)
		{
			return false;
		}
		if (IsSeason != other.IsSeason)
		{
			return false;
		}
		if (IsSolo != other.IsSolo)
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
		if (HasName)
		{
			num ^= Name.GetHashCode();
		}
		if (HasGbidClass)
		{
			num ^= GbidClass.GetHashCode();
		}
		if (HasIsHardcore)
		{
			num ^= IsHardcore.GetHashCode();
		}
		if (HasIsFemale)
		{
			num ^= IsFemale.GetHashCode();
		}
		if (HasIsSeason)
		{
			num ^= IsSeason.GetHashCode();
		}
		if (HasIsSolo)
		{
			num ^= IsSolo.GetHashCode();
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
		if (HasName)
		{
			output.WriteRawTag(10);
			output.WriteString(Name);
		}
		if (HasGbidClass)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(GbidClass);
		}
		if (HasIsHardcore)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsHardcore);
		}
		if (HasIsFemale)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsFemale);
		}
		if (HasIsSeason)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsSeason);
		}
		if (HasIsSolo)
		{
			output.WriteRawTag(48);
			output.WriteBool(IsSolo);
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
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasGbidClass)
		{
			num += 5;
		}
		if (HasIsHardcore)
		{
			num += 2;
		}
		if (HasIsFemale)
		{
			num += 2;
		}
		if (HasIsSeason)
		{
			num += 2;
		}
		if (HasIsSolo)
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
	public void MergeFrom(HeroCreateParams other)
	{
		if (other != null)
		{
			if (other.HasName)
			{
				Name = other.Name;
			}
			if (other.HasGbidClass)
			{
				GbidClass = other.GbidClass;
			}
			if (other.HasIsHardcore)
			{
				IsHardcore = other.IsHardcore;
			}
			if (other.HasIsFemale)
			{
				IsFemale = other.IsFemale;
			}
			if (other.HasIsSeason)
			{
				IsSeason = other.IsSeason;
			}
			if (other.HasIsSolo)
			{
				IsSolo = other.IsSolo;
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
				Name = input.ReadString();
				break;
			case 21u:
				GbidClass = input.ReadSFixed32();
				break;
			case 24u:
				IsHardcore = input.ReadBool();
				break;
			case 32u:
				IsFemale = input.ReadBool();
				break;
			case 40u:
				IsSeason = input.ReadBool();
				break;
			case 48u:
				IsSolo = input.ReadBool();
				break;
			}
		}
	}
}
