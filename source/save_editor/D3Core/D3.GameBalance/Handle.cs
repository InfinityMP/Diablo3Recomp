using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.GameBalance;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Handle : IMessage<Handle>, IMessage, IEquatable<Handle>, IDeepCloneable<Handle>, IBufferMessage
{
	private static readonly MessageParser<Handle> _parser = new MessageParser<Handle>(() => new Handle());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GameBalanceTypeFieldNumber = 1;

	private static readonly int GameBalanceTypeDefaultValue = -1;

	private int gameBalanceType_;

	public const int GbidFieldNumber = 2;

	private static readonly int GbidDefaultValue = -1;

	private int gbid_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Handle> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GameBalanceReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameBalanceType
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gameBalanceType_;
			}
			return GameBalanceTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gameBalanceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameBalanceType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Gbid
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return gbid_;
			}
			return GbidDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gbid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbid => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Handle()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Handle(Handle other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gameBalanceType_ = other.gameBalanceType_;
		gbid_ = other.gbid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Handle Clone()
	{
		return new Handle(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameBalanceType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbid()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Handle);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Handle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GameBalanceType != other.GameBalanceType)
		{
			return false;
		}
		if (Gbid != other.Gbid)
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
		if (HasGameBalanceType)
		{
			num ^= GameBalanceType.GetHashCode();
		}
		if (HasGbid)
		{
			num ^= Gbid.GetHashCode();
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
		if (HasGameBalanceType)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(GameBalanceType);
		}
		if (HasGbid)
		{
			output.WriteRawTag(21);
			output.WriteSFixed32(Gbid);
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
		if (HasGameBalanceType)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(GameBalanceType);
		}
		if (HasGbid)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Handle other)
	{
		if (other != null)
		{
			if (other.HasGameBalanceType)
			{
				GameBalanceType = other.GameBalanceType;
			}
			if (other.HasGbid)
			{
				Gbid = other.Gbid;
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
				GameBalanceType = input.ReadSInt32();
				break;
			case 21u:
				Gbid = input.ReadSFixed32();
				break;
			}
		}
	}
}
