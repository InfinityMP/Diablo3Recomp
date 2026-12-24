using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.AttributeSerializer;
using D3.CosmeticItems;
using D3.GameBalance;
using D3.ItemCrafting;
using D3.Items;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedDefinition : IMessage<SavedDefinition>, IMessage, IEquatable<SavedDefinition>, IDeepCloneable<SavedDefinition>, IBufferMessage
{
	private static readonly MessageParser<SavedDefinition> _parser = new MessageParser<SavedDefinition>(() => new SavedDefinition());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VersionFieldNumber = 1;

	private static readonly uint VersionDefaultValue = 0u;

	private uint version_;

	public const int DigestFieldNumber = 2;

	private Digest digest_;

	public const int SavedAttributesFieldNumber = 3;

	private SavedAttributes savedAttributes_;

	public const int SeenTutorialsFieldNumber = 9;

	private static readonly ByteString SeenTutorialsDefaultValue = ByteString.Empty;

	private ByteString seenTutorials_;

	public const int NumVoteKicksParticipatedInFieldNumber = 10;

	private static readonly long NumVoteKicksParticipatedInDefaultValue = 0L;

	private long numVoteKicksParticipatedIn_;

	public const int NumVoteKicksInitiatedFieldNumber = 11;

	private static readonly long NumVoteKicksInitiatedDefaultValue = 0L;

	private long numVoteKicksInitiated_;

	public const int NumPublicGamesNoKickFieldNumber = 12;

	private static readonly long NumPublicGamesNoKickDefaultValue = 0L;

	private long numPublicGamesNoKick_;

	public const int TimesVoteKickedFieldNumber = 13;

	private static readonly long TimesVoteKickedDefaultValue = 0L;

	private long timesVoteKicked_;

	public const int CreateTimeFieldNumber = 19;

	private static readonly uint CreateTimeDefaultValue = 0u;

	private uint createTime_;

	public const int NumGroupsCreatedDeprecatedFieldNumber = 22;

	private static readonly uint NumGroupsCreatedDeprecatedDefaultValue = 0u;

	private uint numGroupsCreatedDeprecated_;

	public const int PartitionsFieldNumber = 20;

	private static readonly FieldCodec<AccountPartition> _repeated_partitions_codec = FieldCodec.ForMessage(162u, AccountPartition.Parser);

	private readonly RepeatedField<AccountPartition> partitions_ = new RepeatedField<AccountPartition>();

	public const int DeprecatedSavedAttributesHardcoreFieldNumber = 4;

	private SavedAttributes deprecatedSavedAttributesHardcore_;

	public const int DeprecatedNormalSharedSavedItemsFieldNumber = 5;

	private ItemList deprecatedNormalSharedSavedItems_;

	public const int DeprecatedHardcoreSharedSavedItemsFieldNumber = 6;

	private ItemList deprecatedHardcoreSharedSavedItems_;

	public const int DeprecatedCrafterNormalDataFieldNumber = 7;

	private CrafterSavedData deprecatedCrafterNormalData_;

	public const int DeprecatedCrafterHardcoreDataFieldNumber = 8;

	private CrafterSavedData deprecatedCrafterHardcoreData_;

	public const int DeprecatedGoldIdNormalFieldNumber = 14;

	private EntityId deprecatedGoldIdNormal_;

	public const int DeprecatedGoldIdHardcoreFieldNumber = 15;

	private EntityId deprecatedGoldIdHardcore_;

	public const int DeprecatedStashIconsNormalFieldNumber = 16;

	private static readonly ByteString DeprecatedStashIconsNormalDefaultValue = ByteString.Empty;

	private ByteString deprecatedStashIconsNormal_;

	public const int DeprecatedAcceptedLicenseBitsFieldNumber = 17;

	private static readonly ulong DeprecatedAcceptedLicenseBitsDefaultValue = 0uL;

	private ulong deprecatedAcceptedLicenseBits_;

	public const int DeprecatedStashIconsHardcoreFieldNumber = 18;

	private static readonly ByteString DeprecatedStashIconsHardcoreDefaultValue = ByteString.Empty;

	private ByteString deprecatedStashIconsHardcore_;

	public const int ConsoleDataFieldNumber = 21;

	private ConsoleData consoleData_;

	public const int AccountWideTransmogDataFieldNumber = 23;

	private BitPackedGbidArray accountWideTransmogData_;

	public const int AccountWideCosmeticItemDataFieldNumber = 24;

	private CosmeticItemSavedData accountWideCosmeticItemData_;

	public const int AccountWideCurrencyDataFieldNumber = 26;

	private CurrencySavedData accountWideCurrencyData_;

	public const int DeliveredRewardsFieldNumber = 27;

	private DeliveredRewards deliveredRewards_;

	public const int ConsumablesFieldNumber = 28;

	private Consumables consumables_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedDefinition> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Version
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return version_;
			}
			return VersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersion => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest Digest
	{
		get
		{
			return digest_;
		}
		set
		{
			digest_ = value;
		}
	}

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
	public ByteString SeenTutorials
	{
		get
		{
			return seenTutorials_ ?? SeenTutorialsDefaultValue;
		}
		set
		{
			seenTutorials_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeenTutorials => seenTutorials_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumVoteKicksParticipatedIn
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return numVoteKicksParticipatedIn_;
			}
			return NumVoteKicksParticipatedInDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			numVoteKicksParticipatedIn_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumVoteKicksParticipatedIn => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumVoteKicksInitiated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return numVoteKicksInitiated_;
			}
			return NumVoteKicksInitiatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			numVoteKicksInitiated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumVoteKicksInitiated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumPublicGamesNoKick
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return numPublicGamesNoKick_;
			}
			return NumPublicGamesNoKickDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			numPublicGamesNoKick_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumPublicGamesNoKick => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimesVoteKicked
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return timesVoteKicked_;
			}
			return TimesVoteKickedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			timesVoteKicked_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimesVoteKicked => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return createTime_;
			}
			return CreateTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreateTime => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NumGroupsCreatedDeprecated
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return numGroupsCreatedDeprecated_;
			}
			return NumGroupsCreatedDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			numGroupsCreatedDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumGroupsCreatedDeprecated => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AccountPartition> Partitions => partitions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes DeprecatedSavedAttributesHardcore
	{
		get
		{
			return deprecatedSavedAttributesHardcore_;
		}
		set
		{
			deprecatedSavedAttributesHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemList DeprecatedNormalSharedSavedItems
	{
		get
		{
			return deprecatedNormalSharedSavedItems_;
		}
		set
		{
			deprecatedNormalSharedSavedItems_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemList DeprecatedHardcoreSharedSavedItems
	{
		get
		{
			return deprecatedHardcoreSharedSavedItems_;
		}
		set
		{
			deprecatedHardcoreSharedSavedItems_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData DeprecatedCrafterNormalData
	{
		get
		{
			return deprecatedCrafterNormalData_;
		}
		set
		{
			deprecatedCrafterNormalData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData DeprecatedCrafterHardcoreData
	{
		get
		{
			return deprecatedCrafterHardcoreData_;
		}
		set
		{
			deprecatedCrafterHardcoreData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId DeprecatedGoldIdNormal
	{
		get
		{
			return deprecatedGoldIdNormal_;
		}
		set
		{
			deprecatedGoldIdNormal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId DeprecatedGoldIdHardcore
	{
		get
		{
			return deprecatedGoldIdHardcore_;
		}
		set
		{
			deprecatedGoldIdHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString DeprecatedStashIconsNormal
	{
		get
		{
			return deprecatedStashIconsNormal_ ?? DeprecatedStashIconsNormalDefaultValue;
		}
		set
		{
			deprecatedStashIconsNormal_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedStashIconsNormal => deprecatedStashIconsNormal_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DeprecatedAcceptedLicenseBits
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return deprecatedAcceptedLicenseBits_;
			}
			return DeprecatedAcceptedLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			deprecatedAcceptedLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedAcceptedLicenseBits => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString DeprecatedStashIconsHardcore
	{
		get
		{
			return deprecatedStashIconsHardcore_ ?? DeprecatedStashIconsHardcoreDefaultValue;
		}
		set
		{
			deprecatedStashIconsHardcore_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedStashIconsHardcore => deprecatedStashIconsHardcore_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleData ConsoleData
	{
		get
		{
			return consoleData_;
		}
		set
		{
			consoleData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray AccountWideTransmogData
	{
		get
		{
			return accountWideTransmogData_;
		}
		set
		{
			accountWideTransmogData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CosmeticItemSavedData AccountWideCosmeticItemData
	{
		get
		{
			return accountWideCosmeticItemData_;
		}
		set
		{
			accountWideCosmeticItemData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CurrencySavedData AccountWideCurrencyData
	{
		get
		{
			return accountWideCurrencyData_;
		}
		set
		{
			accountWideCurrencyData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeliveredRewards DeliveredRewards
	{
		get
		{
			return deliveredRewards_;
		}
		set
		{
			deliveredRewards_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumables Consumables
	{
		get
		{
			return consumables_;
		}
		set
		{
			consumables_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition(SavedDefinition other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		version_ = other.version_;
		digest_ = ((other.digest_ != null) ? other.digest_.Clone() : null);
		savedAttributes_ = ((other.savedAttributes_ != null) ? other.savedAttributes_.Clone() : null);
		seenTutorials_ = other.seenTutorials_;
		numVoteKicksParticipatedIn_ = other.numVoteKicksParticipatedIn_;
		numVoteKicksInitiated_ = other.numVoteKicksInitiated_;
		numPublicGamesNoKick_ = other.numPublicGamesNoKick_;
		timesVoteKicked_ = other.timesVoteKicked_;
		createTime_ = other.createTime_;
		numGroupsCreatedDeprecated_ = other.numGroupsCreatedDeprecated_;
		partitions_ = other.partitions_.Clone();
		deprecatedSavedAttributesHardcore_ = ((other.deprecatedSavedAttributesHardcore_ != null) ? other.deprecatedSavedAttributesHardcore_.Clone() : null);
		deprecatedNormalSharedSavedItems_ = ((other.deprecatedNormalSharedSavedItems_ != null) ? other.deprecatedNormalSharedSavedItems_.Clone() : null);
		deprecatedHardcoreSharedSavedItems_ = ((other.deprecatedHardcoreSharedSavedItems_ != null) ? other.deprecatedHardcoreSharedSavedItems_.Clone() : null);
		deprecatedCrafterNormalData_ = ((other.deprecatedCrafterNormalData_ != null) ? other.deprecatedCrafterNormalData_.Clone() : null);
		deprecatedCrafterHardcoreData_ = ((other.deprecatedCrafterHardcoreData_ != null) ? other.deprecatedCrafterHardcoreData_.Clone() : null);
		deprecatedGoldIdNormal_ = ((other.deprecatedGoldIdNormal_ != null) ? other.deprecatedGoldIdNormal_.Clone() : null);
		deprecatedGoldIdHardcore_ = ((other.deprecatedGoldIdHardcore_ != null) ? other.deprecatedGoldIdHardcore_.Clone() : null);
		deprecatedStashIconsNormal_ = other.deprecatedStashIconsNormal_;
		deprecatedAcceptedLicenseBits_ = other.deprecatedAcceptedLicenseBits_;
		deprecatedStashIconsHardcore_ = other.deprecatedStashIconsHardcore_;
		consoleData_ = ((other.consoleData_ != null) ? other.consoleData_.Clone() : null);
		accountWideTransmogData_ = ((other.accountWideTransmogData_ != null) ? other.accountWideTransmogData_.Clone() : null);
		accountWideCosmeticItemData_ = ((other.accountWideCosmeticItemData_ != null) ? other.accountWideCosmeticItemData_.Clone() : null);
		accountWideCurrencyData_ = ((other.accountWideCurrencyData_ != null) ? other.accountWideCurrencyData_.Clone() : null);
		deliveredRewards_ = ((other.deliveredRewards_ != null) ? other.deliveredRewards_.Clone() : null);
		consumables_ = ((other.consumables_ != null) ? other.consumables_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition Clone()
	{
		return new SavedDefinition(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeenTutorials()
	{
		seenTutorials_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumVoteKicksParticipatedIn()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumVoteKicksInitiated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumPublicGamesNoKick()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimesVoteKicked()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreateTime()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumGroupsCreatedDeprecated()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedStashIconsNormal()
	{
		deprecatedStashIconsNormal_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedAcceptedLicenseBits()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedStashIconsHardcore()
	{
		deprecatedStashIconsHardcore_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedDefinition);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedDefinition other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!object.Equals(Digest, other.Digest))
		{
			return false;
		}
		if (!object.Equals(SavedAttributes, other.SavedAttributes))
		{
			return false;
		}
		if (SeenTutorials != other.SeenTutorials)
		{
			return false;
		}
		if (NumVoteKicksParticipatedIn != other.NumVoteKicksParticipatedIn)
		{
			return false;
		}
		if (NumVoteKicksInitiated != other.NumVoteKicksInitiated)
		{
			return false;
		}
		if (NumPublicGamesNoKick != other.NumPublicGamesNoKick)
		{
			return false;
		}
		if (TimesVoteKicked != other.TimesVoteKicked)
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (NumGroupsCreatedDeprecated != other.NumGroupsCreatedDeprecated)
		{
			return false;
		}
		if (!partitions_.Equals(other.partitions_))
		{
			return false;
		}
		if (!object.Equals(DeprecatedSavedAttributesHardcore, other.DeprecatedSavedAttributesHardcore))
		{
			return false;
		}
		if (!object.Equals(DeprecatedNormalSharedSavedItems, other.DeprecatedNormalSharedSavedItems))
		{
			return false;
		}
		if (!object.Equals(DeprecatedHardcoreSharedSavedItems, other.DeprecatedHardcoreSharedSavedItems))
		{
			return false;
		}
		if (!object.Equals(DeprecatedCrafterNormalData, other.DeprecatedCrafterNormalData))
		{
			return false;
		}
		if (!object.Equals(DeprecatedCrafterHardcoreData, other.DeprecatedCrafterHardcoreData))
		{
			return false;
		}
		if (!object.Equals(DeprecatedGoldIdNormal, other.DeprecatedGoldIdNormal))
		{
			return false;
		}
		if (!object.Equals(DeprecatedGoldIdHardcore, other.DeprecatedGoldIdHardcore))
		{
			return false;
		}
		if (DeprecatedStashIconsNormal != other.DeprecatedStashIconsNormal)
		{
			return false;
		}
		if (DeprecatedAcceptedLicenseBits != other.DeprecatedAcceptedLicenseBits)
		{
			return false;
		}
		if (DeprecatedStashIconsHardcore != other.DeprecatedStashIconsHardcore)
		{
			return false;
		}
		if (!object.Equals(ConsoleData, other.ConsoleData))
		{
			return false;
		}
		if (!object.Equals(AccountWideTransmogData, other.AccountWideTransmogData))
		{
			return false;
		}
		if (!object.Equals(AccountWideCosmeticItemData, other.AccountWideCosmeticItemData))
		{
			return false;
		}
		if (!object.Equals(AccountWideCurrencyData, other.AccountWideCurrencyData))
		{
			return false;
		}
		if (!object.Equals(DeliveredRewards, other.DeliveredRewards))
		{
			return false;
		}
		if (!object.Equals(Consumables, other.Consumables))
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
		if (HasVersion)
		{
			num ^= Version.GetHashCode();
		}
		if (digest_ != null)
		{
			num ^= Digest.GetHashCode();
		}
		if (savedAttributes_ != null)
		{
			num ^= SavedAttributes.GetHashCode();
		}
		if (HasSeenTutorials)
		{
			num ^= SeenTutorials.GetHashCode();
		}
		if (HasNumVoteKicksParticipatedIn)
		{
			num ^= NumVoteKicksParticipatedIn.GetHashCode();
		}
		if (HasNumVoteKicksInitiated)
		{
			num ^= NumVoteKicksInitiated.GetHashCode();
		}
		if (HasNumPublicGamesNoKick)
		{
			num ^= NumPublicGamesNoKick.GetHashCode();
		}
		if (HasTimesVoteKicked)
		{
			num ^= TimesVoteKicked.GetHashCode();
		}
		if (HasCreateTime)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (HasNumGroupsCreatedDeprecated)
		{
			num ^= NumGroupsCreatedDeprecated.GetHashCode();
		}
		num ^= partitions_.GetHashCode();
		if (deprecatedSavedAttributesHardcore_ != null)
		{
			num ^= DeprecatedSavedAttributesHardcore.GetHashCode();
		}
		if (deprecatedNormalSharedSavedItems_ != null)
		{
			num ^= DeprecatedNormalSharedSavedItems.GetHashCode();
		}
		if (deprecatedHardcoreSharedSavedItems_ != null)
		{
			num ^= DeprecatedHardcoreSharedSavedItems.GetHashCode();
		}
		if (deprecatedCrafterNormalData_ != null)
		{
			num ^= DeprecatedCrafterNormalData.GetHashCode();
		}
		if (deprecatedCrafterHardcoreData_ != null)
		{
			num ^= DeprecatedCrafterHardcoreData.GetHashCode();
		}
		if (deprecatedGoldIdNormal_ != null)
		{
			num ^= DeprecatedGoldIdNormal.GetHashCode();
		}
		if (deprecatedGoldIdHardcore_ != null)
		{
			num ^= DeprecatedGoldIdHardcore.GetHashCode();
		}
		if (HasDeprecatedStashIconsNormal)
		{
			num ^= DeprecatedStashIconsNormal.GetHashCode();
		}
		if (HasDeprecatedAcceptedLicenseBits)
		{
			num ^= DeprecatedAcceptedLicenseBits.GetHashCode();
		}
		if (HasDeprecatedStashIconsHardcore)
		{
			num ^= DeprecatedStashIconsHardcore.GetHashCode();
		}
		if (consoleData_ != null)
		{
			num ^= ConsoleData.GetHashCode();
		}
		if (accountWideTransmogData_ != null)
		{
			num ^= AccountWideTransmogData.GetHashCode();
		}
		if (accountWideCosmeticItemData_ != null)
		{
			num ^= AccountWideCosmeticItemData.GetHashCode();
		}
		if (accountWideCurrencyData_ != null)
		{
			num ^= AccountWideCurrencyData.GetHashCode();
		}
		if (deliveredRewards_ != null)
		{
			num ^= DeliveredRewards.GetHashCode();
		}
		if (consumables_ != null)
		{
			num ^= Consumables.GetHashCode();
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
		if (HasVersion)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Version);
		}
		if (digest_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Digest);
		}
		if (savedAttributes_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SavedAttributes);
		}
		if (deprecatedSavedAttributesHardcore_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(DeprecatedSavedAttributesHardcore);
		}
		if (deprecatedNormalSharedSavedItems_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(DeprecatedNormalSharedSavedItems);
		}
		if (deprecatedHardcoreSharedSavedItems_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(DeprecatedHardcoreSharedSavedItems);
		}
		if (deprecatedCrafterNormalData_ != null)
		{
			output.WriteRawTag(58);
			output.WriteMessage(DeprecatedCrafterNormalData);
		}
		if (deprecatedCrafterHardcoreData_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(DeprecatedCrafterHardcoreData);
		}
		if (HasSeenTutorials)
		{
			output.WriteRawTag(74);
			output.WriteBytes(SeenTutorials);
		}
		if (HasNumVoteKicksParticipatedIn)
		{
			output.WriteRawTag(81);
			output.WriteSFixed64(NumVoteKicksParticipatedIn);
		}
		if (HasNumVoteKicksInitiated)
		{
			output.WriteRawTag(89);
			output.WriteSFixed64(NumVoteKicksInitiated);
		}
		if (HasNumPublicGamesNoKick)
		{
			output.WriteRawTag(97);
			output.WriteSFixed64(NumPublicGamesNoKick);
		}
		if (HasTimesVoteKicked)
		{
			output.WriteRawTag(105);
			output.WriteSFixed64(TimesVoteKicked);
		}
		if (deprecatedGoldIdNormal_ != null)
		{
			output.WriteRawTag(114);
			output.WriteMessage(DeprecatedGoldIdNormal);
		}
		if (deprecatedGoldIdHardcore_ != null)
		{
			output.WriteRawTag(122);
			output.WriteMessage(DeprecatedGoldIdHardcore);
		}
		if (HasDeprecatedStashIconsNormal)
		{
			output.WriteRawTag(130, 1);
			output.WriteBytes(DeprecatedStashIconsNormal);
		}
		if (HasDeprecatedAcceptedLicenseBits)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt64(DeprecatedAcceptedLicenseBits);
		}
		if (HasDeprecatedStashIconsHardcore)
		{
			output.WriteRawTag(146, 1);
			output.WriteBytes(DeprecatedStashIconsHardcore);
		}
		if (HasCreateTime)
		{
			output.WriteRawTag(152, 1);
			output.WriteUInt32(CreateTime);
		}
		partitions_.WriteTo(ref output, _repeated_partitions_codec);
		if (consoleData_ != null)
		{
			output.WriteRawTag(170, 1);
			output.WriteMessage(ConsoleData);
		}
		if (HasNumGroupsCreatedDeprecated)
		{
			output.WriteRawTag(176, 1);
			output.WriteUInt32(NumGroupsCreatedDeprecated);
		}
		if (accountWideTransmogData_ != null)
		{
			output.WriteRawTag(186, 1);
			output.WriteMessage(AccountWideTransmogData);
		}
		if (accountWideCosmeticItemData_ != null)
		{
			output.WriteRawTag(194, 1);
			output.WriteMessage(AccountWideCosmeticItemData);
		}
		if (accountWideCurrencyData_ != null)
		{
			output.WriteRawTag(210, 1);
			output.WriteMessage(AccountWideCurrencyData);
		}
		if (deliveredRewards_ != null)
		{
			output.WriteRawTag(218, 1);
			output.WriteMessage(DeliveredRewards);
		}
		if (consumables_ != null)
		{
			output.WriteRawTag(226, 1);
			output.WriteMessage(Consumables);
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
		if (HasVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (digest_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Digest);
		}
		if (savedAttributes_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedAttributes);
		}
		if (HasSeenTutorials)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(SeenTutorials);
		}
		if (HasNumVoteKicksParticipatedIn)
		{
			num += 9;
		}
		if (HasNumVoteKicksInitiated)
		{
			num += 9;
		}
		if (HasNumPublicGamesNoKick)
		{
			num += 9;
		}
		if (HasTimesVoteKicked)
		{
			num += 9;
		}
		if (HasCreateTime)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		if (HasNumGroupsCreatedDeprecated)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NumGroupsCreatedDeprecated);
		}
		num += partitions_.CalculateSize(_repeated_partitions_codec);
		if (deprecatedSavedAttributesHardcore_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedSavedAttributesHardcore);
		}
		if (deprecatedNormalSharedSavedItems_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedNormalSharedSavedItems);
		}
		if (deprecatedHardcoreSharedSavedItems_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedHardcoreSharedSavedItems);
		}
		if (deprecatedCrafterNormalData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedCrafterNormalData);
		}
		if (deprecatedCrafterHardcoreData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedCrafterHardcoreData);
		}
		if (deprecatedGoldIdNormal_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedGoldIdNormal);
		}
		if (deprecatedGoldIdHardcore_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedGoldIdHardcore);
		}
		if (HasDeprecatedStashIconsNormal)
		{
			num += 2 + CodedOutputStream.ComputeBytesSize(DeprecatedStashIconsNormal);
		}
		if (HasDeprecatedAcceptedLicenseBits)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(DeprecatedAcceptedLicenseBits);
		}
		if (HasDeprecatedStashIconsHardcore)
		{
			num += 2 + CodedOutputStream.ComputeBytesSize(DeprecatedStashIconsHardcore);
		}
		if (consoleData_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ConsoleData);
		}
		if (accountWideTransmogData_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AccountWideTransmogData);
		}
		if (accountWideCosmeticItemData_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AccountWideCosmeticItemData);
		}
		if (accountWideCurrencyData_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AccountWideCurrencyData);
		}
		if (deliveredRewards_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DeliveredRewards);
		}
		if (consumables_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(Consumables);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedDefinition other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasVersion)
		{
			Version = other.Version;
		}
		if (other.digest_ != null)
		{
			if (digest_ == null)
			{
				Digest = new Digest();
			}
			Digest.MergeFrom(other.Digest);
		}
		if (other.savedAttributes_ != null)
		{
			if (savedAttributes_ == null)
			{
				SavedAttributes = new SavedAttributes();
			}
			SavedAttributes.MergeFrom(other.SavedAttributes);
		}
		if (other.HasSeenTutorials)
		{
			SeenTutorials = other.SeenTutorials;
		}
		if (other.HasNumVoteKicksParticipatedIn)
		{
			NumVoteKicksParticipatedIn = other.NumVoteKicksParticipatedIn;
		}
		if (other.HasNumVoteKicksInitiated)
		{
			NumVoteKicksInitiated = other.NumVoteKicksInitiated;
		}
		if (other.HasNumPublicGamesNoKick)
		{
			NumPublicGamesNoKick = other.NumPublicGamesNoKick;
		}
		if (other.HasTimesVoteKicked)
		{
			TimesVoteKicked = other.TimesVoteKicked;
		}
		if (other.HasCreateTime)
		{
			CreateTime = other.CreateTime;
		}
		if (other.HasNumGroupsCreatedDeprecated)
		{
			NumGroupsCreatedDeprecated = other.NumGroupsCreatedDeprecated;
		}
		partitions_.Add(other.partitions_);
		if (other.deprecatedSavedAttributesHardcore_ != null)
		{
			if (deprecatedSavedAttributesHardcore_ == null)
			{
				DeprecatedSavedAttributesHardcore = new SavedAttributes();
			}
			DeprecatedSavedAttributesHardcore.MergeFrom(other.DeprecatedSavedAttributesHardcore);
		}
		if (other.deprecatedNormalSharedSavedItems_ != null)
		{
			if (deprecatedNormalSharedSavedItems_ == null)
			{
				DeprecatedNormalSharedSavedItems = new ItemList();
			}
			DeprecatedNormalSharedSavedItems.MergeFrom(other.DeprecatedNormalSharedSavedItems);
		}
		if (other.deprecatedHardcoreSharedSavedItems_ != null)
		{
			if (deprecatedHardcoreSharedSavedItems_ == null)
			{
				DeprecatedHardcoreSharedSavedItems = new ItemList();
			}
			DeprecatedHardcoreSharedSavedItems.MergeFrom(other.DeprecatedHardcoreSharedSavedItems);
		}
		if (other.deprecatedCrafterNormalData_ != null)
		{
			if (deprecatedCrafterNormalData_ == null)
			{
				DeprecatedCrafterNormalData = new CrafterSavedData();
			}
			DeprecatedCrafterNormalData.MergeFrom(other.DeprecatedCrafterNormalData);
		}
		if (other.deprecatedCrafterHardcoreData_ != null)
		{
			if (deprecatedCrafterHardcoreData_ == null)
			{
				DeprecatedCrafterHardcoreData = new CrafterSavedData();
			}
			DeprecatedCrafterHardcoreData.MergeFrom(other.DeprecatedCrafterHardcoreData);
		}
		if (other.deprecatedGoldIdNormal_ != null)
		{
			if (deprecatedGoldIdNormal_ == null)
			{
				DeprecatedGoldIdNormal = new EntityId();
			}
			DeprecatedGoldIdNormal.MergeFrom(other.DeprecatedGoldIdNormal);
		}
		if (other.deprecatedGoldIdHardcore_ != null)
		{
			if (deprecatedGoldIdHardcore_ == null)
			{
				DeprecatedGoldIdHardcore = new EntityId();
			}
			DeprecatedGoldIdHardcore.MergeFrom(other.DeprecatedGoldIdHardcore);
		}
		if (other.HasDeprecatedStashIconsNormal)
		{
			DeprecatedStashIconsNormal = other.DeprecatedStashIconsNormal;
		}
		if (other.HasDeprecatedAcceptedLicenseBits)
		{
			DeprecatedAcceptedLicenseBits = other.DeprecatedAcceptedLicenseBits;
		}
		if (other.HasDeprecatedStashIconsHardcore)
		{
			DeprecatedStashIconsHardcore = other.DeprecatedStashIconsHardcore;
		}
		if (other.consoleData_ != null)
		{
			if (consoleData_ == null)
			{
				ConsoleData = new ConsoleData();
			}
			ConsoleData.MergeFrom(other.ConsoleData);
		}
		if (other.accountWideTransmogData_ != null)
		{
			if (accountWideTransmogData_ == null)
			{
				AccountWideTransmogData = new BitPackedGbidArray();
			}
			AccountWideTransmogData.MergeFrom(other.AccountWideTransmogData);
		}
		if (other.accountWideCosmeticItemData_ != null)
		{
			if (accountWideCosmeticItemData_ == null)
			{
				AccountWideCosmeticItemData = new CosmeticItemSavedData();
			}
			AccountWideCosmeticItemData.MergeFrom(other.AccountWideCosmeticItemData);
		}
		if (other.accountWideCurrencyData_ != null)
		{
			if (accountWideCurrencyData_ == null)
			{
				AccountWideCurrencyData = new CurrencySavedData();
			}
			AccountWideCurrencyData.MergeFrom(other.AccountWideCurrencyData);
		}
		if (other.deliveredRewards_ != null)
		{
			if (deliveredRewards_ == null)
			{
				DeliveredRewards = new DeliveredRewards();
			}
			DeliveredRewards.MergeFrom(other.DeliveredRewards);
		}
		if (other.consumables_ != null)
		{
			if (consumables_ == null)
			{
				Consumables = new Consumables();
			}
			Consumables.MergeFrom(other.Consumables);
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
				Version = input.ReadUInt32();
				break;
			case 18u:
				if (digest_ == null)
				{
					Digest = new Digest();
				}
				input.ReadMessage(Digest);
				break;
			case 26u:
				if (savedAttributes_ == null)
				{
					SavedAttributes = new SavedAttributes();
				}
				input.ReadMessage(SavedAttributes);
				break;
			case 34u:
				if (deprecatedSavedAttributesHardcore_ == null)
				{
					DeprecatedSavedAttributesHardcore = new SavedAttributes();
				}
				input.ReadMessage(DeprecatedSavedAttributesHardcore);
				break;
			case 42u:
				if (deprecatedNormalSharedSavedItems_ == null)
				{
					DeprecatedNormalSharedSavedItems = new ItemList();
				}
				input.ReadMessage(DeprecatedNormalSharedSavedItems);
				break;
			case 50u:
				if (deprecatedHardcoreSharedSavedItems_ == null)
				{
					DeprecatedHardcoreSharedSavedItems = new ItemList();
				}
				input.ReadMessage(DeprecatedHardcoreSharedSavedItems);
				break;
			case 58u:
				if (deprecatedCrafterNormalData_ == null)
				{
					DeprecatedCrafterNormalData = new CrafterSavedData();
				}
				input.ReadMessage(DeprecatedCrafterNormalData);
				break;
			case 66u:
				if (deprecatedCrafterHardcoreData_ == null)
				{
					DeprecatedCrafterHardcoreData = new CrafterSavedData();
				}
				input.ReadMessage(DeprecatedCrafterHardcoreData);
				break;
			case 74u:
				SeenTutorials = input.ReadBytes();
				break;
			case 81u:
				NumVoteKicksParticipatedIn = input.ReadSFixed64();
				break;
			case 89u:
				NumVoteKicksInitiated = input.ReadSFixed64();
				break;
			case 97u:
				NumPublicGamesNoKick = input.ReadSFixed64();
				break;
			case 105u:
				TimesVoteKicked = input.ReadSFixed64();
				break;
			case 114u:
				if (deprecatedGoldIdNormal_ == null)
				{
					DeprecatedGoldIdNormal = new EntityId();
				}
				input.ReadMessage(DeprecatedGoldIdNormal);
				break;
			case 122u:
				if (deprecatedGoldIdHardcore_ == null)
				{
					DeprecatedGoldIdHardcore = new EntityId();
				}
				input.ReadMessage(DeprecatedGoldIdHardcore);
				break;
			case 130u:
				DeprecatedStashIconsNormal = input.ReadBytes();
				break;
			case 136u:
				DeprecatedAcceptedLicenseBits = input.ReadUInt64();
				break;
			case 146u:
				DeprecatedStashIconsHardcore = input.ReadBytes();
				break;
			case 152u:
				CreateTime = input.ReadUInt32();
				break;
			case 162u:
				partitions_.AddEntriesFrom(ref input, _repeated_partitions_codec);
				break;
			case 170u:
				if (consoleData_ == null)
				{
					ConsoleData = new ConsoleData();
				}
				input.ReadMessage(ConsoleData);
				break;
			case 176u:
				NumGroupsCreatedDeprecated = input.ReadUInt32();
				break;
			case 186u:
				if (accountWideTransmogData_ == null)
				{
					AccountWideTransmogData = new BitPackedGbidArray();
				}
				input.ReadMessage(AccountWideTransmogData);
				break;
			case 194u:
				if (accountWideCosmeticItemData_ == null)
				{
					AccountWideCosmeticItemData = new CosmeticItemSavedData();
				}
				input.ReadMessage(AccountWideCosmeticItemData);
				break;
			case 210u:
				if (accountWideCurrencyData_ == null)
				{
					AccountWideCurrencyData = new CurrencySavedData();
				}
				input.ReadMessage(AccountWideCurrencyData);
				break;
			case 218u:
				if (deliveredRewards_ == null)
				{
					DeliveredRewards = new DeliveredRewards();
				}
				input.ReadMessage(DeliveredRewards);
				break;
			case 226u:
				if (consumables_ == null)
				{
					Consumables = new Consumables();
				}
				input.ReadMessage(Consumables);
				break;
			}
		}
	}
}
