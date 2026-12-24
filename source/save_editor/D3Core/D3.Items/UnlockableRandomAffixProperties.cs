using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class UnlockableRandomAffixProperties : IMessage<UnlockableRandomAffixProperties>, IMessage, IEquatable<UnlockableRandomAffixProperties>, IDeepCloneable<UnlockableRandomAffixProperties>, IBufferMessage
{
	private static readonly MessageParser<UnlockableRandomAffixProperties> _parser = new MessageParser<UnlockableRandomAffixProperties>(() => new UnlockableRandomAffixProperties());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AffixFieldNumber = 1;

	private static readonly int AffixDefaultValue = 0;

	private int affix_;

	public const int UnlockRankFieldNumber = 2;

	private static readonly int UnlockRankDefaultValue = 0;

	private int unlockRank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<UnlockableRandomAffixProperties> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Affix
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return affix_;
			}
			return AffixDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			affix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAffix => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockRank
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return unlockRank_;
			}
			return UnlockRankDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			unlockRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnlockRank => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockableRandomAffixProperties()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockableRandomAffixProperties(UnlockableRandomAffixProperties other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		affix_ = other.affix_;
		unlockRank_ = other.unlockRank_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockableRandomAffixProperties Clone()
	{
		return new UnlockableRandomAffixProperties(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAffix()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnlockRank()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnlockableRandomAffixProperties);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnlockableRandomAffixProperties other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Affix != other.Affix)
		{
			return false;
		}
		if (UnlockRank != other.UnlockRank)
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
		if (HasAffix)
		{
			num ^= Affix.GetHashCode();
		}
		if (HasUnlockRank)
		{
			num ^= UnlockRank.GetHashCode();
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
		if (HasAffix)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(Affix);
		}
		if (HasUnlockRank)
		{
			output.WriteRawTag(16);
			output.WriteInt32(UnlockRank);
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
		if (HasAffix)
		{
			num += 5;
		}
		if (HasUnlockRank)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnlockableRandomAffixProperties other)
	{
		if (other != null)
		{
			if (other.HasAffix)
			{
				Affix = other.Affix;
			}
			if (other.HasUnlockRank)
			{
				UnlockRank = other.UnlockRank;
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
				Affix = input.ReadSFixed32();
				break;
			case 16u:
				UnlockRank = input.ReadInt32();
				break;
			}
		}
	}
}
