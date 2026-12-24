using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SkillWithRune : IMessage<SkillWithRune>, IMessage, IEquatable<SkillWithRune>, IDeepCloneable<SkillWithRune>, IBufferMessage
{
	private static readonly MessageParser<SkillWithRune> _parser = new MessageParser<SkillWithRune>(() => new SkillWithRune());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoSkillFieldNumber = 1;

	private static readonly int SnoSkillDefaultValue = -1;

	private int snoSkill_;

	public const int RuneTypeFieldNumber = 2;

	private static readonly int RuneTypeDefaultValue = -1;

	private int runeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SkillWithRune> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[8];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoSkill
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return snoSkill_;
			}
			return SnoSkillDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			snoSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoSkill => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RuneType
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return runeType_;
			}
			return RuneTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			runeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRuneType => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillWithRune()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillWithRune(SkillWithRune other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoSkill_ = other.snoSkill_;
		runeType_ = other.runeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillWithRune Clone()
	{
		return new SkillWithRune(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoSkill()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRuneType()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillWithRune);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillWithRune other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SnoSkill != other.SnoSkill)
		{
			return false;
		}
		if (RuneType != other.RuneType)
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
		if (HasSnoSkill)
		{
			num ^= SnoSkill.GetHashCode();
		}
		if (HasRuneType)
		{
			num ^= RuneType.GetHashCode();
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
		if (HasSnoSkill)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(SnoSkill);
		}
		if (HasRuneType)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(RuneType);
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
		if (HasSnoSkill)
		{
			num += 5;
		}
		if (HasRuneType)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(RuneType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillWithRune other)
	{
		if (other != null)
		{
			if (other.HasSnoSkill)
			{
				SnoSkill = other.SnoSkill;
			}
			if (other.HasRuneType)
			{
				RuneType = other.RuneType;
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
				SnoSkill = input.ReadSFixed32();
				break;
			case 16u:
				RuneType = input.ReadSInt32();
				break;
			}
		}
	}
}
