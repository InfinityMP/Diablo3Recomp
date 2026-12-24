using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.AttributeSerializer;
using D3.ItemCrafting;
using D3.Items;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AccountPartition : IMessage<AccountPartition>, IMessage, IEquatable<AccountPartition>, IDeepCloneable<AccountPartition>, IBufferMessage
{
	private static readonly MessageParser<AccountPartition> _parser = new MessageParser<AccountPartition>(() => new AccountPartition());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PartitionIdFieldNumber = 1;

	private static readonly int PartitionIdDefaultValue = 0;

	private int partitionId_;

	public const int SavedAttributesFieldNumber = 2;

	private SavedAttributes savedAttributes_;

	public const int ItemsFieldNumber = 3;

	private ItemList items_;

	public const int CrafterDataFieldNumber = 4;

	private CrafterSavedData crafterData_;

	public const int GoldIdDeprecatedFieldNumber = 5;

	private EntityId goldIdDeprecated_;

	public const int StashIconsFieldNumber = 6;

	private static readonly ByteString StashIconsDefaultValue = ByteString.Empty;

	private ByteString stashIcons_;

	public const int AcceptedLicenseBitsFieldNumber = 7;

	private static readonly ulong AcceptedLicenseBitsDefaultValue = 0uL;

	private ulong acceptedLicenseBits_;

	public const int AltLevelFieldNumber = 8;

	private static readonly uint AltLevelDefaultValue = 0u;

	private uint altLevel_;

	public const int CurrencyDataFieldNumber = 9;

	private CurrencySavedData currencyData_;

	public const int FlagsFieldNumber = 10;

	private static readonly uint FlagsDefaultValue = 0u;

	private uint flags_;

	public const int ConsolePartitionDataFieldNumber = 11;

	private ConsolePartitionData consolePartitionData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AccountPartition> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartitionId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return partitionId_;
			}
			return PartitionIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			partitionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPartitionId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes SavedAttributes
	{
		get
		{
			return savedAttributes_;
		}
		set
		{
			savedAttributes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemList Items
	{
		get
		{
			return items_;
		}
		set
		{
			items_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData CrafterData
	{
		get
		{
			return crafterData_;
		}
		set
		{
			crafterData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId GoldIdDeprecated
	{
		get
		{
			return goldIdDeprecated_;
		}
		set
		{
			goldIdDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString StashIcons
	{
		get
		{
			return stashIcons_ ?? StashIconsDefaultValue;
		}
		set
		{
			stashIcons_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStashIcons => stashIcons_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AcceptedLicenseBits
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return acceptedLicenseBits_;
			}
			return AcceptedLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			acceptedLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAcceptedLicenseBits => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AltLevel
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return altLevel_;
			}
			return AltLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			altLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAltLevel => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CurrencySavedData CurrencyData
	{
		get
		{
			return currencyData_;
		}
		set
		{
			currencyData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Flags
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsolePartitionData ConsolePartitionData
	{
		get
		{
			return consolePartitionData_;
		}
		set
		{
			consolePartitionData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountPartition()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountPartition(AccountPartition other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		partitionId_ = other.partitionId_;
		savedAttributes_ = ((other.savedAttributes_ != null) ? other.savedAttributes_.Clone() : null);
		items_ = ((other.items_ != null) ? other.items_.Clone() : null);
		crafterData_ = ((other.crafterData_ != null) ? other.crafterData_.Clone() : null);
		goldIdDeprecated_ = ((other.goldIdDeprecated_ != null) ? other.goldIdDeprecated_.Clone() : null);
		stashIcons_ = other.stashIcons_;
		acceptedLicenseBits_ = other.acceptedLicenseBits_;
		altLevel_ = other.altLevel_;
		currencyData_ = ((other.currencyData_ != null) ? other.currencyData_.Clone() : null);
		flags_ = other.flags_;
		consolePartitionData_ = ((other.consolePartitionData_ != null) ? other.consolePartitionData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountPartition Clone()
	{
		return new AccountPartition(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPartitionId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStashIcons()
	{
		stashIcons_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAcceptedLicenseBits()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAltLevel()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AccountPartition);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AccountPartition other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PartitionId != other.PartitionId)
		{
			return false;
		}
		if (!object.Equals(SavedAttributes, other.SavedAttributes))
		{
			return false;
		}
		if (!object.Equals(Items, other.Items))
		{
			return false;
		}
		if (!object.Equals(CrafterData, other.CrafterData))
		{
			return false;
		}
		if (!object.Equals(GoldIdDeprecated, other.GoldIdDeprecated))
		{
			return false;
		}
		if (StashIcons != other.StashIcons)
		{
			return false;
		}
		if (AcceptedLicenseBits != other.AcceptedLicenseBits)
		{
			return false;
		}
		if (AltLevel != other.AltLevel)
		{
			return false;
		}
		if (!object.Equals(CurrencyData, other.CurrencyData))
		{
			return false;
		}
		if (Flags != other.Flags)
		{
			return false;
		}
		if (!object.Equals(ConsolePartitionData, other.ConsolePartitionData))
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
		if (HasPartitionId)
		{
			num ^= PartitionId.GetHashCode();
		}
		if (savedAttributes_ != null)
		{
			num ^= SavedAttributes.GetHashCode();
		}
		if (items_ != null)
		{
			num ^= Items.GetHashCode();
		}
		if (crafterData_ != null)
		{
			num ^= CrafterData.GetHashCode();
		}
		if (goldIdDeprecated_ != null)
		{
			num ^= GoldIdDeprecated.GetHashCode();
		}
		if (HasStashIcons)
		{
			num ^= StashIcons.GetHashCode();
		}
		if (HasAcceptedLicenseBits)
		{
			num ^= AcceptedLicenseBits.GetHashCode();
		}
		if (HasAltLevel)
		{
			num ^= AltLevel.GetHashCode();
		}
		if (currencyData_ != null)
		{
			num ^= CurrencyData.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
		}
		if (consolePartitionData_ != null)
		{
			num ^= ConsolePartitionData.GetHashCode();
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
		if (HasPartitionId)
		{
			output.WriteRawTag(8);
			output.WriteInt32(PartitionId);
		}
		if (savedAttributes_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(SavedAttributes);
		}
		if (items_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Items);
		}
		if (crafterData_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(CrafterData);
		}
		if (goldIdDeprecated_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(GoldIdDeprecated);
		}
		if (HasStashIcons)
		{
			output.WriteRawTag(50);
			output.WriteBytes(StashIcons);
		}
		if (HasAcceptedLicenseBits)
		{
			output.WriteRawTag(56);
			output.WriteUInt64(AcceptedLicenseBits);
		}
		if (HasAltLevel)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(AltLevel);
		}
		if (currencyData_ != null)
		{
			output.WriteRawTag(74);
			output.WriteMessage(CurrencyData);
		}
		if (HasFlags)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(Flags);
		}
		if (consolePartitionData_ != null)
		{
			output.WriteRawTag(90);
			output.WriteMessage(ConsolePartitionData);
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
		if (HasPartitionId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartitionId);
		}
		if (savedAttributes_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedAttributes);
		}
		if (items_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Items);
		}
		if (crafterData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CrafterData);
		}
		if (goldIdDeprecated_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GoldIdDeprecated);
		}
		if (HasStashIcons)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(StashIcons);
		}
		if (HasAcceptedLicenseBits)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AcceptedLicenseBits);
		}
		if (HasAltLevel)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AltLevel);
		}
		if (currencyData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrencyData);
		}
		if (HasFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Flags);
		}
		if (consolePartitionData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ConsolePartitionData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AccountPartition other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasPartitionId)
		{
			PartitionId = other.PartitionId;
		}
		if (other.savedAttributes_ != null)
		{
			if (savedAttributes_ == null)
			{
				SavedAttributes = new SavedAttributes();
			}
			SavedAttributes.MergeFrom(other.SavedAttributes);
		}
		if (other.items_ != null)
		{
			if (items_ == null)
			{
				Items = new ItemList();
			}
			Items.MergeFrom(other.Items);
		}
		if (other.crafterData_ != null)
		{
			if (crafterData_ == null)
			{
				CrafterData = new CrafterSavedData();
			}
			CrafterData.MergeFrom(other.CrafterData);
		}
		if (other.goldIdDeprecated_ != null)
		{
			if (goldIdDeprecated_ == null)
			{
				GoldIdDeprecated = new EntityId();
			}
			GoldIdDeprecated.MergeFrom(other.GoldIdDeprecated);
		}
		if (other.HasStashIcons)
		{
			StashIcons = other.StashIcons;
		}
		if (other.HasAcceptedLicenseBits)
		{
			AcceptedLicenseBits = other.AcceptedLicenseBits;
		}
		if (other.HasAltLevel)
		{
			AltLevel = other.AltLevel;
		}
		if (other.currencyData_ != null)
		{
			if (currencyData_ == null)
			{
				CurrencyData = new CurrencySavedData();
			}
			CurrencyData.MergeFrom(other.CurrencyData);
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
		}
		if (other.consolePartitionData_ != null)
		{
			if (consolePartitionData_ == null)
			{
				ConsolePartitionData = new ConsolePartitionData();
			}
			ConsolePartitionData.MergeFrom(other.ConsolePartitionData);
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
				PartitionId = input.ReadInt32();
				break;
			case 18u:
				if (savedAttributes_ == null)
				{
					SavedAttributes = new SavedAttributes();
				}
				input.ReadMessage(SavedAttributes);
				break;
			case 26u:
				if (items_ == null)
				{
					Items = new ItemList();
				}
				input.ReadMessage(Items);
				break;
			case 34u:
				if (crafterData_ == null)
				{
					CrafterData = new CrafterSavedData();
				}
				input.ReadMessage(CrafterData);
				break;
			case 42u:
				if (goldIdDeprecated_ == null)
				{
					GoldIdDeprecated = new EntityId();
				}
				input.ReadMessage(GoldIdDeprecated);
				break;
			case 50u:
				StashIcons = input.ReadBytes();
				break;
			case 56u:
				AcceptedLicenseBits = input.ReadUInt64();
				break;
			case 64u:
				AltLevel = input.ReadUInt32();
				break;
			case 74u:
				if (currencyData_ == null)
				{
					CurrencyData = new CurrencySavedData();
				}
				input.ReadMessage(CurrencyData);
				break;
			case 80u:
				Flags = input.ReadUInt32();
				break;
			case 90u:
				if (consolePartitionData_ == null)
				{
					ConsolePartitionData = new ConsolePartitionData();
				}
				input.ReadMessage(ConsolePartitionData);
				break;
			}
		}
	}
}
