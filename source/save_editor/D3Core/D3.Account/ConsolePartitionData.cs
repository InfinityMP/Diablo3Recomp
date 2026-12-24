using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Items;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsolePartitionData : IMessage<ConsolePartitionData>, IMessage, IEquatable<ConsolePartitionData>, IDeepCloneable<ConsolePartitionData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class SeasonalRolloverItem : IMessage<SeasonalRolloverItem>, IMessage, IEquatable<SeasonalRolloverItem>, IDeepCloneable<SeasonalRolloverItem>, IBufferMessage
		{
			private static readonly MessageParser<SeasonalRolloverItem> _parser = new MessageParser<SeasonalRolloverItem>(() => new SeasonalRolloverItem());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ItemFieldNumber = 1;

			private SavedItem item_;

			public const int CreateTimeFieldNumber = 2;

			private static readonly uint CreateTimeDefaultValue = 0u;

			private uint createTime_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<SeasonalRolloverItem> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ConsolePartitionData.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SavedItem Item
			{
				get
				{
					return item_;
				}
				set
				{
					item_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CreateTime
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return createTime_;
					}
					return CreateTimeDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					createTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCreateTime => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SeasonalRolloverItem()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SeasonalRolloverItem(SeasonalRolloverItem other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				item_ = ((other.item_ != null) ? other.item_.Clone() : null);
				createTime_ = other.createTime_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SeasonalRolloverItem Clone()
			{
				return new SeasonalRolloverItem(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCreateTime()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as SeasonalRolloverItem);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(SeasonalRolloverItem other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Item, other.Item))
				{
					return false;
				}
				if (CreateTime != other.CreateTime)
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
				if (item_ != null)
				{
					num ^= Item.GetHashCode();
				}
				if (HasCreateTime)
				{
					num ^= CreateTime.GetHashCode();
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
				if (item_ != null)
				{
					output.WriteRawTag(10);
					output.WriteMessage(Item);
				}
				if (HasCreateTime)
				{
					output.WriteRawTag(16);
					output.WriteUInt32(CreateTime);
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
				if (item_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(Item);
				}
				if (HasCreateTime)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CreateTime);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(SeasonalRolloverItem other)
			{
				if (other == null)
				{
					return;
				}
				if (other.item_ != null)
				{
					if (item_ == null)
					{
						Item = new SavedItem();
					}
					Item.MergeFrom(other.Item);
				}
				if (other.HasCreateTime)
				{
					CreateTime = other.CreateTime;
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
						if (item_ == null)
						{
							Item = new SavedItem();
						}
						input.ReadMessage(Item);
						break;
					case 16u:
						CreateTime = input.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ConsolePartitionData> _parser = new MessageParser<ConsolePartitionData>(() => new ConsolePartitionData());

	private UnknownFieldSet _unknownFields;

	public const int SeasonalGiftGbidsRedeemedFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_seasonalGiftGbidsRedeemed_codec = FieldCodec.ForSInt32(8u);

	private readonly RepeatedField<int> seasonalGiftGbidsRedeemed_ = new RepeatedField<int>();

	public const int SeasonalRolloverItemFieldNumber = 2;

	private static readonly FieldCodec<Types.SeasonalRolloverItem> _repeated_seasonalRolloverItem_codec = FieldCodec.ForMessage(18u, Types.SeasonalRolloverItem.Parser);

	private readonly RepeatedField<Types.SeasonalRolloverItem> seasonalRolloverItem_ = new RepeatedField<Types.SeasonalRolloverItem>();

	public const int ConsoleRandomTransmuteSeedListFieldNumber = 3;

	private ConsoleRandomTransmuteSeedList consoleRandomTransmuteSeedList_;

	public const int SeasonalGiftGbidsRedeemedSetFieldNumber = 4;

	private static readonly FieldCodec<uint> _repeated_seasonalGiftGbidsRedeemedSet_codec = FieldCodec.ForUInt32(32u);

	private readonly RepeatedField<uint> seasonalGiftGbidsRedeemedSet_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsolePartitionData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SeasonalGiftGbidsRedeemed => seasonalGiftGbidsRedeemed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.SeasonalRolloverItem> SeasonalRolloverItem => seasonalRolloverItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomTransmuteSeedList ConsoleRandomTransmuteSeedList
	{
		get
		{
			return consoleRandomTransmuteSeedList_;
		}
		set
		{
			consoleRandomTransmuteSeedList_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> SeasonalGiftGbidsRedeemedSet => seasonalGiftGbidsRedeemedSet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsolePartitionData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsolePartitionData(ConsolePartitionData other)
		: this()
	{
		seasonalGiftGbidsRedeemed_ = other.seasonalGiftGbidsRedeemed_.Clone();
		seasonalRolloverItem_ = other.seasonalRolloverItem_.Clone();
		consoleRandomTransmuteSeedList_ = ((other.consoleRandomTransmuteSeedList_ != null) ? other.consoleRandomTransmuteSeedList_.Clone() : null);
		seasonalGiftGbidsRedeemedSet_ = other.seasonalGiftGbidsRedeemedSet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsolePartitionData Clone()
	{
		return new ConsolePartitionData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsolePartitionData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsolePartitionData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!seasonalGiftGbidsRedeemed_.Equals(other.seasonalGiftGbidsRedeemed_))
		{
			return false;
		}
		if (!seasonalRolloverItem_.Equals(other.seasonalRolloverItem_))
		{
			return false;
		}
		if (!object.Equals(ConsoleRandomTransmuteSeedList, other.ConsoleRandomTransmuteSeedList))
		{
			return false;
		}
		if (!seasonalGiftGbidsRedeemedSet_.Equals(other.seasonalGiftGbidsRedeemedSet_))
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
		num ^= seasonalGiftGbidsRedeemed_.GetHashCode();
		num ^= seasonalRolloverItem_.GetHashCode();
		if (consoleRandomTransmuteSeedList_ != null)
		{
			num ^= ConsoleRandomTransmuteSeedList.GetHashCode();
		}
		num ^= seasonalGiftGbidsRedeemedSet_.GetHashCode();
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
		seasonalGiftGbidsRedeemed_.WriteTo(ref output, _repeated_seasonalGiftGbidsRedeemed_codec);
		seasonalRolloverItem_.WriteTo(ref output, _repeated_seasonalRolloverItem_codec);
		if (consoleRandomTransmuteSeedList_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(ConsoleRandomTransmuteSeedList);
		}
		seasonalGiftGbidsRedeemedSet_.WriteTo(ref output, _repeated_seasonalGiftGbidsRedeemedSet_codec);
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
		num += seasonalGiftGbidsRedeemed_.CalculateSize(_repeated_seasonalGiftGbidsRedeemed_codec);
		num += seasonalRolloverItem_.CalculateSize(_repeated_seasonalRolloverItem_codec);
		if (consoleRandomTransmuteSeedList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ConsoleRandomTransmuteSeedList);
		}
		num += seasonalGiftGbidsRedeemedSet_.CalculateSize(_repeated_seasonalGiftGbidsRedeemedSet_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsolePartitionData other)
	{
		if (other == null)
		{
			return;
		}
		seasonalGiftGbidsRedeemed_.Add(other.seasonalGiftGbidsRedeemed_);
		seasonalRolloverItem_.Add(other.seasonalRolloverItem_);
		if (other.consoleRandomTransmuteSeedList_ != null)
		{
			if (consoleRandomTransmuteSeedList_ == null)
			{
				ConsoleRandomTransmuteSeedList = new ConsoleRandomTransmuteSeedList();
			}
			ConsoleRandomTransmuteSeedList.MergeFrom(other.ConsoleRandomTransmuteSeedList);
		}
		seasonalGiftGbidsRedeemedSet_.Add(other.seasonalGiftGbidsRedeemedSet_);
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
			case 10u:
				seasonalGiftGbidsRedeemed_.AddEntriesFrom(ref input, _repeated_seasonalGiftGbidsRedeemed_codec);
				break;
			case 18u:
				seasonalRolloverItem_.AddEntriesFrom(ref input, _repeated_seasonalRolloverItem_codec);
				break;
			case 26u:
				if (consoleRandomTransmuteSeedList_ == null)
				{
					ConsoleRandomTransmuteSeedList = new ConsoleRandomTransmuteSeedList();
				}
				input.ReadMessage(ConsoleRandomTransmuteSeedList);
				break;
			case 32u:
			case 34u:
				seasonalGiftGbidsRedeemedSet_.AddEntriesFrom(ref input, _repeated_seasonalGiftGbidsRedeemedSet_codec);
				break;
			}
		}
	}
}
