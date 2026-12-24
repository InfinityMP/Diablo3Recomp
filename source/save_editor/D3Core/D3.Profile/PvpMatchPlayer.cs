using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PvpMatchPlayer : IMessage<PvpMatchPlayer>, IMessage, IEquatable<PvpMatchPlayer>, IDeepCloneable<PvpMatchPlayer>, IBufferMessage
{
	private static readonly MessageParser<PvpMatchPlayer> _parser = new MessageParser<PvpMatchPlayer>(() => new PvpMatchPlayer());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AccountIdFieldNumber = 1;

	private static readonly ulong AccountIdDefaultValue = 0uL;

	private ulong accountId_;

	public const int GbidClassFieldNumber = 2;

	private static readonly uint GbidClassDefaultValue = 0u;

	private uint gbidClass_;

	public const int IsFemaleFieldNumber = 3;

	private static readonly bool IsFemaleDefaultValue = false;

	private bool isFemale_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PvpMatchPlayer> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[12];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AccountId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return accountId_;
			}
			return AccountIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			accountId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAccountId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GbidClass
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return gbidClass_;
			}
			return GbidClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gbidClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidClass => (_hasBits0 & 2) != 0;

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
	public PvpMatchPlayer()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayer(PvpMatchPlayer other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		accountId_ = other.accountId_;
		gbidClass_ = other.gbidClass_;
		isFemale_ = other.isFemale_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayer Clone()
	{
		return new PvpMatchPlayer(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAccountId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidClass()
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
	public override bool Equals(object other)
	{
		return Equals(other as PvpMatchPlayer);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PvpMatchPlayer other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AccountId != other.AccountId)
		{
			return false;
		}
		if (GbidClass != other.GbidClass)
		{
			return false;
		}
		if (IsFemale != other.IsFemale)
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
		if (HasAccountId)
		{
			num ^= AccountId.GetHashCode();
		}
		if (HasGbidClass)
		{
			num ^= GbidClass.GetHashCode();
		}
		if (HasIsFemale)
		{
			num ^= IsFemale.GetHashCode();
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
		if (HasAccountId)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(AccountId);
		}
		if (HasGbidClass)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(GbidClass);
		}
		if (HasIsFemale)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsFemale);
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
		if (HasAccountId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AccountId);
		}
		if (HasGbidClass)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GbidClass);
		}
		if (HasIsFemale)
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
	public void MergeFrom(PvpMatchPlayer other)
	{
		if (other != null)
		{
			if (other.HasAccountId)
			{
				AccountId = other.AccountId;
			}
			if (other.HasGbidClass)
			{
				GbidClass = other.GbidClass;
			}
			if (other.HasIsFemale)
			{
				IsFemale = other.IsFemale;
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
				AccountId = input.ReadUInt64();
				break;
			case 16u:
				GbidClass = input.ReadUInt32();
				break;
			case 24u:
				IsFemale = input.ReadBool();
				break;
			}
		}
	}
}
