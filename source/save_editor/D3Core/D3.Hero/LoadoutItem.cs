using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class LoadoutItem : IMessage<LoadoutItem>, IMessage, IEquatable<LoadoutItem>, IDeepCloneable<LoadoutItem>, IBufferMessage
{
	private static readonly MessageParser<LoadoutItem> _parser = new MessageParser<LoadoutItem>(() => new LoadoutItem());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemIdLowFieldNumber = 1;

	private static readonly long ItemIdLowDefaultValue = 0L;

	private long itemIdLow_;

	public const int GbidSocketsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_gbidSockets_codec = FieldCodec.ForSFixed32(21u);

	private readonly RepeatedField<int> gbidSockets_ = new RepeatedField<int>();

	public const int SoulShardIdLowFieldNumber = 3;

	private static readonly long SoulShardIdLowDefaultValue = 0L;

	private long soulShardIdLow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LoadoutItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[15];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemIdLow
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return itemIdLow_;
			}
			return ItemIdLowDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			itemIdLow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemIdLow => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GbidSockets => gbidSockets_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SoulShardIdLow
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return soulShardIdLow_;
			}
			return SoulShardIdLowDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			soulShardIdLow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSoulShardIdLow => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutItem(LoadoutItem other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		itemIdLow_ = other.itemIdLow_;
		gbidSockets_ = other.gbidSockets_.Clone();
		soulShardIdLow_ = other.soulShardIdLow_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadoutItem Clone()
	{
		return new LoadoutItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemIdLow()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSoulShardIdLow()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoadoutItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoadoutItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemIdLow != other.ItemIdLow)
		{
			return false;
		}
		if (!gbidSockets_.Equals(other.gbidSockets_))
		{
			return false;
		}
		if (SoulShardIdLow != other.SoulShardIdLow)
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
		if (HasItemIdLow)
		{
			num ^= ItemIdLow.GetHashCode();
		}
		num ^= gbidSockets_.GetHashCode();
		if (HasSoulShardIdLow)
		{
			num ^= SoulShardIdLow.GetHashCode();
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
		if (HasItemIdLow)
		{
			output.WriteRawTag(9);
			output.WriteSFixed64(ItemIdLow);
		}
		gbidSockets_.WriteTo(ref output, _repeated_gbidSockets_codec);
		if (HasSoulShardIdLow)
		{
			output.WriteRawTag(25);
			output.WriteSFixed64(SoulShardIdLow);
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
		if (HasItemIdLow)
		{
			num += 9;
		}
		num += gbidSockets_.CalculateSize(_repeated_gbidSockets_codec);
		if (HasSoulShardIdLow)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoadoutItem other)
	{
		if (other != null)
		{
			if (other.HasItemIdLow)
			{
				ItemIdLow = other.ItemIdLow;
			}
			gbidSockets_.Add(other.gbidSockets_);
			if (other.HasSoulShardIdLow)
			{
				SoulShardIdLow = other.SoulShardIdLow;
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
			case 9u:
				ItemIdLow = input.ReadSFixed64();
				break;
			case 18u:
			case 21u:
				gbidSockets_.AddEntriesFrom(ref input, _repeated_gbidSockets_codec);
				break;
			case 25u:
				SoulShardIdLow = input.ReadSFixed64();
				break;
			}
		}
	}
}
