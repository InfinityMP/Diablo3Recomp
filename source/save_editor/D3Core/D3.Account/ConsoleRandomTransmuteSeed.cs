using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleRandomTransmuteSeed : IMessage<ConsoleRandomTransmuteSeed>, IMessage, IEquatable<ConsoleRandomTransmuteSeed>, IDeepCloneable<ConsoleRandomTransmuteSeed>, IBufferMessage
{
	private static readonly MessageParser<ConsoleRandomTransmuteSeed> _parser = new MessageParser<ConsoleRandomTransmuteSeed>(() => new ConsoleRandomTransmuteSeed());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemSlotKeyFieldNumber = 1;

	private static readonly int ItemSlotKeyDefaultValue = 0;

	private int itemSlotKey_;

	public const int RandomItemSeedFieldNumber = 2;

	private static readonly int RandomItemSeedDefaultValue = 0;

	private int randomItemSeed_;

	public const int RandomItemCarryFieldNumber = 3;

	private static readonly int RandomItemCarryDefaultValue = 666;

	private int randomItemCarry_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleRandomTransmuteSeed> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemSlotKey
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return itemSlotKey_;
			}
			return ItemSlotKeyDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			itemSlotKey_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemSlotKey => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomItemSeed
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return randomItemSeed_;
			}
			return RandomItemSeedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			randomItemSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRandomItemSeed => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomItemCarry
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return randomItemCarry_;
			}
			return RandomItemCarryDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			randomItemCarry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRandomItemCarry => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomTransmuteSeed()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomTransmuteSeed(ConsoleRandomTransmuteSeed other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		itemSlotKey_ = other.itemSlotKey_;
		randomItemSeed_ = other.randomItemSeed_;
		randomItemCarry_ = other.randomItemCarry_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomTransmuteSeed Clone()
	{
		return new ConsoleRandomTransmuteSeed(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemSlotKey()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRandomItemSeed()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRandomItemCarry()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsoleRandomTransmuteSeed);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsoleRandomTransmuteSeed other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemSlotKey != other.ItemSlotKey)
		{
			return false;
		}
		if (RandomItemSeed != other.RandomItemSeed)
		{
			return false;
		}
		if (RandomItemCarry != other.RandomItemCarry)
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
		if (HasItemSlotKey)
		{
			num ^= ItemSlotKey.GetHashCode();
		}
		if (HasRandomItemSeed)
		{
			num ^= RandomItemSeed.GetHashCode();
		}
		if (HasRandomItemCarry)
		{
			num ^= RandomItemCarry.GetHashCode();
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
		if (HasItemSlotKey)
		{
			output.WriteRawTag(8);
			output.WriteSInt32(ItemSlotKey);
		}
		if (HasRandomItemSeed)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(RandomItemSeed);
		}
		if (HasRandomItemCarry)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(RandomItemCarry);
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
		if (HasItemSlotKey)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemSlotKey);
		}
		if (HasRandomItemSeed)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(RandomItemSeed);
		}
		if (HasRandomItemCarry)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(RandomItemCarry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsoleRandomTransmuteSeed other)
	{
		if (other != null)
		{
			if (other.HasItemSlotKey)
			{
				ItemSlotKey = other.ItemSlotKey;
			}
			if (other.HasRandomItemSeed)
			{
				RandomItemSeed = other.RandomItemSeed;
			}
			if (other.HasRandomItemCarry)
			{
				RandomItemCarry = other.RandomItemCarry;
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
				ItemSlotKey = input.ReadSInt32();
				break;
			case 16u:
				RandomItemSeed = input.ReadSInt32();
				break;
			case 24u:
				RandomItemCarry = input.ReadSInt32();
				break;
			}
		}
	}
}
