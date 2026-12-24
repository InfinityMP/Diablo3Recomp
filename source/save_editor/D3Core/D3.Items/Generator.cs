using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.GameBalance;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Generator : IMessage<Generator>, IMessage, IEquatable<Generator>, IDeepCloneable<Generator>, IBufferMessage
{
	private static readonly MessageParser<Generator> _parser = new MessageParser<Generator>(() => new Generator());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SeedFieldNumber = 1;

	private static readonly uint SeedDefaultValue = 0u;

	private uint seed_;

	public const int GbHandleFieldNumber = 2;

	private Handle gbHandle_;

	public const int BaseAffixesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_baseAffixes_codec = FieldCodec.ForSFixed32(29u);

	private readonly RepeatedField<int> baseAffixes_ = new RepeatedField<int>();

	public const int RareItemNameFieldNumber = 4;

	private RareItemName rareItemName_;

	public const int DeprecatedEnchantAffixFieldNumber = 5;

	private static readonly int DeprecatedEnchantAffixDefaultValue = -1;

	private int deprecatedEnchantAffix_;

	public const int FlagsFieldNumber = 6;

	private static readonly uint FlagsDefaultValue = 0u;

	private uint flags_;

	public const int DurabilityFieldNumber = 7;

	private static readonly uint DurabilityDefaultValue = 0u;

	private uint durability_;

	public const int StackSizeFieldNumber = 8;

	private static readonly ulong StackSizeDefaultValue = 0uL;

	private ulong stackSize_;

	public const int DyeTypeFieldNumber = 9;

	private static readonly uint DyeTypeDefaultValue = 0u;

	private uint dyeType_;

	public const int ItemQualityLevelFieldNumber = 10;

	private static readonly int ItemQualityLevelDefaultValue = 1;

	private int itemQualityLevel_;

	public const int ItemBindingLevelFieldNumber = 11;

	private static readonly int ItemBindingLevelDefaultValue = 0;

	private int itemBindingLevel_;

	public const int MaxDurabilityFieldNumber = 12;

	private static readonly uint MaxDurabilityDefaultValue = 0u;

	private uint maxDurability_;

	public const int ContentsFieldNumber = 13;

	private static readonly FieldCodec<EmbeddedGenerator> _repeated_contents_codec = FieldCodec.ForMessage(106u, EmbeddedGenerator.Parser);

	private readonly RepeatedField<EmbeddedGenerator> contents_ = new RepeatedField<EmbeddedGenerator>();

	public const int ItemUnlockTimestampFieldNumber = 14;

	private static readonly ulong ItemUnlockTimestampDefaultValue = 0uL;

	private ulong itemUnlockTimestamp_;

	public const int DeprecatedEnchantRangeValFieldNumber = 15;

	private static readonly uint DeprecatedEnchantRangeValDefaultValue = 0u;

	private uint deprecatedEnchantRangeVal_;

	public const int LegendaryItemLevelFieldNumber = 16;

	private static readonly uint LegendaryItemLevelDefaultValue = 0u;

	private uint legendaryItemLevel_;

	public const int TransmogGbidFieldNumber = 17;

	private static readonly int TransmogGbidDefaultValue = -1;

	private int transmogGbid_;

	public const int SeasonCreatedFieldNumber = 18;

	private static readonly uint SeasonCreatedDefaultValue = 0u;

	private uint seasonCreated_;

	public const int MaxDurabilityOriginalFieldNumber = 19;

	private static readonly uint MaxDurabilityOriginalDefaultValue = 0u;

	private uint maxDurabilityOriginal_;

	public const int EnchantedAffixOldFieldNumber = 20;

	private static readonly int EnchantedAffixOldDefaultValue = -1;

	private int enchantedAffixOld_;

	public const int EnchantedAffixNewFieldNumber = 21;

	private static readonly int EnchantedAffixNewDefaultValue = -1;

	private int enchantedAffixNew_;

	public const int LegendaryBaseItemGbidFieldNumber = 22;

	private static readonly int LegendaryBaseItemGbidDefaultValue = -1;

	private int legendaryBaseItemGbid_;

	public const int EnchantedAffixSeedFieldNumber = 23;

	private static readonly uint EnchantedAffixSeedDefaultValue = 0u;

	private uint enchantedAffixSeed_;

	public const int EnchantedAffixCountFieldNumber = 24;

	private static readonly uint EnchantedAffixCountDefaultValue = 0u;

	private uint enchantedAffixCount_;

	public const int TradeAccountIdFieldNumber = 25;

	private static readonly FieldCodec<ulong> _repeated_tradeAccountId_codec = FieldCodec.ForUInt64(200u);

	private readonly RepeatedField<ulong> tradeAccountId_ = new RepeatedField<ulong>();

	public const int TradeTicksLeftFieldNumber = 26;

	private static readonly uint TradeTicksLeftDefaultValue = 0u;

	private uint tradeTicksLeft_;

	public const int JewelRankFieldNumber = 27;

	private static readonly int JewelRankDefaultValue = 0;

	private int jewelRank_;

	public const int ConsoleMaxLevelFieldNumber = 28;

	private static readonly uint ConsoleMaxLevelDefaultValue = 0u;

	private uint consoleMaxLevel_;

	public const int ConsolePromoItemFieldNumber = 29;

	private static readonly bool ConsolePromoItemDefaultValue = false;

	private bool consolePromoItem_;

	public const int HardcoreFieldNumber = 30;

	private static readonly bool HardcoreDefaultValue = false;

	private bool hardcore_;

	public const int DeprecatedCraftedItemLevelFieldNumber = 31;

	private static readonly uint DeprecatedCraftedItemLevelDefaultValue = 0u;

	private uint deprecatedCraftedItemLevel_;

	public const int CubeEnchantedGemTypeFieldNumber = 32;

	private static readonly uint CubeEnchantedGemTypeDefaultValue = 0u;

	private uint cubeEnchantedGemType_;

	public const int CubeEnchantedGemRankFieldNumber = 33;

	private static readonly int CubeEnchantedGemRankDefaultValue = -1;

	private int cubeEnchantedGemRank_;

	public const int UnlockableRandomAffixPropertiesFieldNumber = 34;

	private static readonly FieldCodec<UnlockableRandomAffixProperties> _repeated_unlockableRandomAffixProperties_codec = FieldCodec.ForMessage(274u, D3.Items.UnlockableRandomAffixProperties.Parser);

	private readonly RepeatedField<UnlockableRandomAffixProperties> unlockableRandomAffixProperties_ = new RepeatedField<UnlockableRandomAffixProperties>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Generator> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Seed
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return seed_;
			}
			return SeedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			seed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeed => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Handle GbHandle
	{
		get
		{
			return gbHandle_;
		}
		set
		{
			gbHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BaseAffixes => baseAffixes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RareItemName RareItemName
	{
		get
		{
			return rareItemName_;
		}
		set
		{
			rareItemName_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeprecatedEnchantAffix
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return deprecatedEnchantAffix_;
			}
			return DeprecatedEnchantAffixDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			deprecatedEnchantAffix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedEnchantAffix => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Flags
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Durability
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return durability_;
			}
			return DurabilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			durability_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDurability => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong StackSize
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return stackSize_;
			}
			return StackSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			stackSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStackSize => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DyeType
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return dyeType_;
			}
			return DyeTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			dyeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDyeType => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemQualityLevel
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return itemQualityLevel_;
			}
			return ItemQualityLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			itemQualityLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemQualityLevel => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemBindingLevel
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return itemBindingLevel_;
			}
			return ItemBindingLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			itemBindingLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemBindingLevel => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxDurability
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return maxDurability_;
			}
			return MaxDurabilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			maxDurability_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxDurability => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EmbeddedGenerator> Contents => contents_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ItemUnlockTimestamp
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return itemUnlockTimestamp_;
			}
			return ItemUnlockTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			itemUnlockTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemUnlockTimestamp => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedEnchantRangeVal
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return deprecatedEnchantRangeVal_;
			}
			return DeprecatedEnchantRangeValDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			deprecatedEnchantRangeVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedEnchantRangeVal => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LegendaryItemLevel
	{
		get
		{
			if ((_hasBits0 & 0x800) != 0)
			{
				return legendaryItemLevel_;
			}
			return LegendaryItemLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			legendaryItemLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLegendaryItemLevel => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TransmogGbid
	{
		get
		{
			if ((_hasBits0 & 0x1000) != 0)
			{
				return transmogGbid_;
			}
			return TransmogGbidDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			transmogGbid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTransmogGbid => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonCreated
	{
		get
		{
			if ((_hasBits0 & 0x2000) != 0)
			{
				return seasonCreated_;
			}
			return SeasonCreatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			seasonCreated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonCreated => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxDurabilityOriginal
	{
		get
		{
			if ((_hasBits0 & 0x4000) != 0)
			{
				return maxDurabilityOriginal_;
			}
			return MaxDurabilityOriginalDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			maxDurabilityOriginal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxDurabilityOriginal => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnchantedAffixOld
	{
		get
		{
			if ((_hasBits0 & 0x8000) != 0)
			{
				return enchantedAffixOld_;
			}
			return EnchantedAffixOldDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			enchantedAffixOld_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnchantedAffixOld => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnchantedAffixNew
	{
		get
		{
			if ((_hasBits0 & 0x10000) != 0)
			{
				return enchantedAffixNew_;
			}
			return EnchantedAffixNewDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			enchantedAffixNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnchantedAffixNew => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LegendaryBaseItemGbid
	{
		get
		{
			if ((_hasBits0 & 0x20000) != 0)
			{
				return legendaryBaseItemGbid_;
			}
			return LegendaryBaseItemGbidDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			legendaryBaseItemGbid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLegendaryBaseItemGbid => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EnchantedAffixSeed
	{
		get
		{
			if ((_hasBits0 & 0x40000) != 0)
			{
				return enchantedAffixSeed_;
			}
			return EnchantedAffixSeedDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			enchantedAffixSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnchantedAffixSeed => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EnchantedAffixCount
	{
		get
		{
			if ((_hasBits0 & 0x80000) != 0)
			{
				return enchantedAffixCount_;
			}
			return EnchantedAffixCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			enchantedAffixCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEnchantedAffixCount => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> TradeAccountId => tradeAccountId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TradeTicksLeft
	{
		get
		{
			if ((_hasBits0 & 0x100000) != 0)
			{
				return tradeTicksLeft_;
			}
			return TradeTicksLeftDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			tradeTicksLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTradeTicksLeft => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JewelRank
	{
		get
		{
			if ((_hasBits0 & 0x200000) != 0)
			{
				return jewelRank_;
			}
			return JewelRankDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			jewelRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJewelRank => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ConsoleMaxLevel
	{
		get
		{
			if ((_hasBits0 & 0x400000) != 0)
			{
				return consoleMaxLevel_;
			}
			return ConsoleMaxLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			consoleMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConsoleMaxLevel => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ConsolePromoItem
	{
		get
		{
			if ((_hasBits0 & 0x800000) != 0)
			{
				return consolePromoItem_;
			}
			return ConsolePromoItemDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			consolePromoItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConsolePromoItem => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Hardcore
	{
		get
		{
			if ((_hasBits0 & 0x1000000) != 0)
			{
				return hardcore_;
			}
			return HardcoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			hardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHardcore => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedCraftedItemLevel
	{
		get
		{
			if ((_hasBits0 & 0x2000000) != 0)
			{
				return deprecatedCraftedItemLevel_;
			}
			return DeprecatedCraftedItemLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			deprecatedCraftedItemLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedCraftedItemLevel => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CubeEnchantedGemType
	{
		get
		{
			if ((_hasBits0 & 0x4000000) != 0)
			{
				return cubeEnchantedGemType_;
			}
			return CubeEnchantedGemTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 67108864;
			cubeEnchantedGemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCubeEnchantedGemType => (_hasBits0 & 0x4000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CubeEnchantedGemRank
	{
		get
		{
			if ((_hasBits0 & 0x8000000) != 0)
			{
				return cubeEnchantedGemRank_;
			}
			return CubeEnchantedGemRankDefaultValue;
		}
		set
		{
			_hasBits0 |= 134217728;
			cubeEnchantedGemRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCubeEnchantedGemRank => (_hasBits0 & 0x8000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UnlockableRandomAffixProperties> UnlockableRandomAffixProperties => unlockableRandomAffixProperties_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Generator()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Generator(Generator other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		seed_ = other.seed_;
		gbHandle_ = ((other.gbHandle_ != null) ? other.gbHandle_.Clone() : null);
		baseAffixes_ = other.baseAffixes_.Clone();
		rareItemName_ = ((other.rareItemName_ != null) ? other.rareItemName_.Clone() : null);
		deprecatedEnchantAffix_ = other.deprecatedEnchantAffix_;
		flags_ = other.flags_;
		durability_ = other.durability_;
		stackSize_ = other.stackSize_;
		dyeType_ = other.dyeType_;
		itemQualityLevel_ = other.itemQualityLevel_;
		itemBindingLevel_ = other.itemBindingLevel_;
		maxDurability_ = other.maxDurability_;
		contents_ = other.contents_.Clone();
		itemUnlockTimestamp_ = other.itemUnlockTimestamp_;
		deprecatedEnchantRangeVal_ = other.deprecatedEnchantRangeVal_;
		legendaryItemLevel_ = other.legendaryItemLevel_;
		transmogGbid_ = other.transmogGbid_;
		seasonCreated_ = other.seasonCreated_;
		maxDurabilityOriginal_ = other.maxDurabilityOriginal_;
		enchantedAffixOld_ = other.enchantedAffixOld_;
		enchantedAffixNew_ = other.enchantedAffixNew_;
		legendaryBaseItemGbid_ = other.legendaryBaseItemGbid_;
		enchantedAffixSeed_ = other.enchantedAffixSeed_;
		enchantedAffixCount_ = other.enchantedAffixCount_;
		tradeAccountId_ = other.tradeAccountId_.Clone();
		tradeTicksLeft_ = other.tradeTicksLeft_;
		jewelRank_ = other.jewelRank_;
		consoleMaxLevel_ = other.consoleMaxLevel_;
		consolePromoItem_ = other.consolePromoItem_;
		hardcore_ = other.hardcore_;
		deprecatedCraftedItemLevel_ = other.deprecatedCraftedItemLevel_;
		cubeEnchantedGemType_ = other.cubeEnchantedGemType_;
		cubeEnchantedGemRank_ = other.cubeEnchantedGemRank_;
		unlockableRandomAffixProperties_ = other.unlockableRandomAffixProperties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Generator Clone()
	{
		return new Generator(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeed()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedEnchantAffix()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDurability()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStackSize()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDyeType()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemQualityLevel()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemBindingLevel()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxDurability()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemUnlockTimestamp()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedEnchantRangeVal()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLegendaryItemLevel()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTransmogGbid()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonCreated()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxDurabilityOriginal()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnchantedAffixOld()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnchantedAffixNew()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLegendaryBaseItemGbid()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnchantedAffixSeed()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnchantedAffixCount()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTradeTicksLeft()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJewelRank()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConsoleMaxLevel()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConsolePromoItem()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHardcore()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedCraftedItemLevel()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCubeEnchantedGemType()
	{
		_hasBits0 &= -67108865;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCubeEnchantedGemRank()
	{
		_hasBits0 &= -134217729;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Generator);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Generator other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Seed != other.Seed)
		{
			return false;
		}
		if (!object.Equals(GbHandle, other.GbHandle))
		{
			return false;
		}
		if (!baseAffixes_.Equals(other.baseAffixes_))
		{
			return false;
		}
		if (!object.Equals(RareItemName, other.RareItemName))
		{
			return false;
		}
		if (DeprecatedEnchantAffix != other.DeprecatedEnchantAffix)
		{
			return false;
		}
		if (Flags != other.Flags)
		{
			return false;
		}
		if (Durability != other.Durability)
		{
			return false;
		}
		if (StackSize != other.StackSize)
		{
			return false;
		}
		if (DyeType != other.DyeType)
		{
			return false;
		}
		if (ItemQualityLevel != other.ItemQualityLevel)
		{
			return false;
		}
		if (ItemBindingLevel != other.ItemBindingLevel)
		{
			return false;
		}
		if (MaxDurability != other.MaxDurability)
		{
			return false;
		}
		if (!contents_.Equals(other.contents_))
		{
			return false;
		}
		if (ItemUnlockTimestamp != other.ItemUnlockTimestamp)
		{
			return false;
		}
		if (DeprecatedEnchantRangeVal != other.DeprecatedEnchantRangeVal)
		{
			return false;
		}
		if (LegendaryItemLevel != other.LegendaryItemLevel)
		{
			return false;
		}
		if (TransmogGbid != other.TransmogGbid)
		{
			return false;
		}
		if (SeasonCreated != other.SeasonCreated)
		{
			return false;
		}
		if (MaxDurabilityOriginal != other.MaxDurabilityOriginal)
		{
			return false;
		}
		if (EnchantedAffixOld != other.EnchantedAffixOld)
		{
			return false;
		}
		if (EnchantedAffixNew != other.EnchantedAffixNew)
		{
			return false;
		}
		if (LegendaryBaseItemGbid != other.LegendaryBaseItemGbid)
		{
			return false;
		}
		if (EnchantedAffixSeed != other.EnchantedAffixSeed)
		{
			return false;
		}
		if (EnchantedAffixCount != other.EnchantedAffixCount)
		{
			return false;
		}
		if (!tradeAccountId_.Equals(other.tradeAccountId_))
		{
			return false;
		}
		if (TradeTicksLeft != other.TradeTicksLeft)
		{
			return false;
		}
		if (JewelRank != other.JewelRank)
		{
			return false;
		}
		if (ConsoleMaxLevel != other.ConsoleMaxLevel)
		{
			return false;
		}
		if (ConsolePromoItem != other.ConsolePromoItem)
		{
			return false;
		}
		if (Hardcore != other.Hardcore)
		{
			return false;
		}
		if (DeprecatedCraftedItemLevel != other.DeprecatedCraftedItemLevel)
		{
			return false;
		}
		if (CubeEnchantedGemType != other.CubeEnchantedGemType)
		{
			return false;
		}
		if (CubeEnchantedGemRank != other.CubeEnchantedGemRank)
		{
			return false;
		}
		if (!unlockableRandomAffixProperties_.Equals(other.unlockableRandomAffixProperties_))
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
		if (HasSeed)
		{
			num ^= Seed.GetHashCode();
		}
		if (gbHandle_ != null)
		{
			num ^= GbHandle.GetHashCode();
		}
		num ^= baseAffixes_.GetHashCode();
		if (rareItemName_ != null)
		{
			num ^= RareItemName.GetHashCode();
		}
		if (HasDeprecatedEnchantAffix)
		{
			num ^= DeprecatedEnchantAffix.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
		}
		if (HasDurability)
		{
			num ^= Durability.GetHashCode();
		}
		if (HasStackSize)
		{
			num ^= StackSize.GetHashCode();
		}
		if (HasDyeType)
		{
			num ^= DyeType.GetHashCode();
		}
		if (HasItemQualityLevel)
		{
			num ^= ItemQualityLevel.GetHashCode();
		}
		if (HasItemBindingLevel)
		{
			num ^= ItemBindingLevel.GetHashCode();
		}
		if (HasMaxDurability)
		{
			num ^= MaxDurability.GetHashCode();
		}
		num ^= contents_.GetHashCode();
		if (HasItemUnlockTimestamp)
		{
			num ^= ItemUnlockTimestamp.GetHashCode();
		}
		if (HasDeprecatedEnchantRangeVal)
		{
			num ^= DeprecatedEnchantRangeVal.GetHashCode();
		}
		if (HasLegendaryItemLevel)
		{
			num ^= LegendaryItemLevel.GetHashCode();
		}
		if (HasTransmogGbid)
		{
			num ^= TransmogGbid.GetHashCode();
		}
		if (HasSeasonCreated)
		{
			num ^= SeasonCreated.GetHashCode();
		}
		if (HasMaxDurabilityOriginal)
		{
			num ^= MaxDurabilityOriginal.GetHashCode();
		}
		if (HasEnchantedAffixOld)
		{
			num ^= EnchantedAffixOld.GetHashCode();
		}
		if (HasEnchantedAffixNew)
		{
			num ^= EnchantedAffixNew.GetHashCode();
		}
		if (HasLegendaryBaseItemGbid)
		{
			num ^= LegendaryBaseItemGbid.GetHashCode();
		}
		if (HasEnchantedAffixSeed)
		{
			num ^= EnchantedAffixSeed.GetHashCode();
		}
		if (HasEnchantedAffixCount)
		{
			num ^= EnchantedAffixCount.GetHashCode();
		}
		num ^= tradeAccountId_.GetHashCode();
		if (HasTradeTicksLeft)
		{
			num ^= TradeTicksLeft.GetHashCode();
		}
		if (HasJewelRank)
		{
			num ^= JewelRank.GetHashCode();
		}
		if (HasConsoleMaxLevel)
		{
			num ^= ConsoleMaxLevel.GetHashCode();
		}
		if (HasConsolePromoItem)
		{
			num ^= ConsolePromoItem.GetHashCode();
		}
		if (HasHardcore)
		{
			num ^= Hardcore.GetHashCode();
		}
		if (HasDeprecatedCraftedItemLevel)
		{
			num ^= DeprecatedCraftedItemLevel.GetHashCode();
		}
		if (HasCubeEnchantedGemType)
		{
			num ^= CubeEnchantedGemType.GetHashCode();
		}
		if (HasCubeEnchantedGemRank)
		{
			num ^= CubeEnchantedGemRank.GetHashCode();
		}
		num ^= unlockableRandomAffixProperties_.GetHashCode();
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
		if (HasSeed)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Seed);
		}
		if (gbHandle_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(GbHandle);
		}
		baseAffixes_.WriteTo(ref output, _repeated_baseAffixes_codec);
		if (rareItemName_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(RareItemName);
		}
		if (HasDeprecatedEnchantAffix)
		{
			output.WriteRawTag(45);
			output.WriteSFixed32(DeprecatedEnchantAffix);
		}
		if (HasFlags)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(Flags);
		}
		if (HasDurability)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(Durability);
		}
		if (HasStackSize)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(StackSize);
		}
		if (HasDyeType)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(DyeType);
		}
		if (HasItemQualityLevel)
		{
			output.WriteRawTag(80);
			output.WriteSInt32(ItemQualityLevel);
		}
		if (HasItemBindingLevel)
		{
			output.WriteRawTag(88);
			output.WriteSInt32(ItemBindingLevel);
		}
		if (HasMaxDurability)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(MaxDurability);
		}
		contents_.WriteTo(ref output, _repeated_contents_codec);
		if (HasItemUnlockTimestamp)
		{
			output.WriteRawTag(112);
			output.WriteUInt64(ItemUnlockTimestamp);
		}
		if (HasDeprecatedEnchantRangeVal)
		{
			output.WriteRawTag(120);
			output.WriteUInt32(DeprecatedEnchantRangeVal);
		}
		if (HasLegendaryItemLevel)
		{
			output.WriteRawTag(128, 1);
			output.WriteUInt32(LegendaryItemLevel);
		}
		if (HasTransmogGbid)
		{
			output.WriteRawTag(141, 1);
			output.WriteSFixed32(TransmogGbid);
		}
		if (HasSeasonCreated)
		{
			output.WriteRawTag(144, 1);
			output.WriteUInt32(SeasonCreated);
		}
		if (HasMaxDurabilityOriginal)
		{
			output.WriteRawTag(152, 1);
			output.WriteUInt32(MaxDurabilityOriginal);
		}
		if (HasEnchantedAffixOld)
		{
			output.WriteRawTag(165, 1);
			output.WriteSFixed32(EnchantedAffixOld);
		}
		if (HasEnchantedAffixNew)
		{
			output.WriteRawTag(173, 1);
			output.WriteSFixed32(EnchantedAffixNew);
		}
		if (HasLegendaryBaseItemGbid)
		{
			output.WriteRawTag(181, 1);
			output.WriteSFixed32(LegendaryBaseItemGbid);
		}
		if (HasEnchantedAffixSeed)
		{
			output.WriteRawTag(184, 1);
			output.WriteUInt32(EnchantedAffixSeed);
		}
		if (HasEnchantedAffixCount)
		{
			output.WriteRawTag(192, 1);
			output.WriteUInt32(EnchantedAffixCount);
		}
		tradeAccountId_.WriteTo(ref output, _repeated_tradeAccountId_codec);
		if (HasTradeTicksLeft)
		{
			output.WriteRawTag(208, 1);
			output.WriteUInt32(TradeTicksLeft);
		}
		if (HasJewelRank)
		{
			output.WriteRawTag(216, 1);
			output.WriteSInt32(JewelRank);
		}
		if (HasConsoleMaxLevel)
		{
			output.WriteRawTag(224, 1);
			output.WriteUInt32(ConsoleMaxLevel);
		}
		if (HasConsolePromoItem)
		{
			output.WriteRawTag(232, 1);
			output.WriteBool(ConsolePromoItem);
		}
		if (HasHardcore)
		{
			output.WriteRawTag(240, 1);
			output.WriteBool(Hardcore);
		}
		if (HasDeprecatedCraftedItemLevel)
		{
			output.WriteRawTag(248, 1);
			output.WriteUInt32(DeprecatedCraftedItemLevel);
		}
		if (HasCubeEnchantedGemType)
		{
			output.WriteRawTag(128, 2);
			output.WriteUInt32(CubeEnchantedGemType);
		}
		if (HasCubeEnchantedGemRank)
		{
			output.WriteRawTag(136, 2);
			output.WriteSInt32(CubeEnchantedGemRank);
		}
		unlockableRandomAffixProperties_.WriteTo(ref output, _repeated_unlockableRandomAffixProperties_codec);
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
		if (HasSeed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Seed);
		}
		if (gbHandle_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GbHandle);
		}
		num += baseAffixes_.CalculateSize(_repeated_baseAffixes_codec);
		if (rareItemName_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RareItemName);
		}
		if (HasDeprecatedEnchantAffix)
		{
			num += 5;
		}
		if (HasFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Flags);
		}
		if (HasDurability)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Durability);
		}
		if (HasStackSize)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(StackSize);
		}
		if (HasDyeType)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DyeType);
		}
		if (HasItemQualityLevel)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemQualityLevel);
		}
		if (HasItemBindingLevel)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemBindingLevel);
		}
		if (HasMaxDurability)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MaxDurability);
		}
		num += contents_.CalculateSize(_repeated_contents_codec);
		if (HasItemUnlockTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ItemUnlockTimestamp);
		}
		if (HasDeprecatedEnchantRangeVal)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedEnchantRangeVal);
		}
		if (HasLegendaryItemLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LegendaryItemLevel);
		}
		if (HasTransmogGbid)
		{
			num += 6;
		}
		if (HasSeasonCreated)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(SeasonCreated);
		}
		if (HasMaxDurabilityOriginal)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MaxDurabilityOriginal);
		}
		if (HasEnchantedAffixOld)
		{
			num += 6;
		}
		if (HasEnchantedAffixNew)
		{
			num += 6;
		}
		if (HasLegendaryBaseItemGbid)
		{
			num += 6;
		}
		if (HasEnchantedAffixSeed)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EnchantedAffixSeed);
		}
		if (HasEnchantedAffixCount)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EnchantedAffixCount);
		}
		num += tradeAccountId_.CalculateSize(_repeated_tradeAccountId_codec);
		if (HasTradeTicksLeft)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(TradeTicksLeft);
		}
		if (HasJewelRank)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(JewelRank);
		}
		if (HasConsoleMaxLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ConsoleMaxLevel);
		}
		if (HasConsolePromoItem)
		{
			num += 3;
		}
		if (HasHardcore)
		{
			num += 3;
		}
		if (HasDeprecatedCraftedItemLevel)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DeprecatedCraftedItemLevel);
		}
		if (HasCubeEnchantedGemType)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CubeEnchantedGemType);
		}
		if (HasCubeEnchantedGemRank)
		{
			num += 2 + CodedOutputStream.ComputeSInt32Size(CubeEnchantedGemRank);
		}
		num += unlockableRandomAffixProperties_.CalculateSize(_repeated_unlockableRandomAffixProperties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Generator other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasSeed)
		{
			Seed = other.Seed;
		}
		if (other.gbHandle_ != null)
		{
			if (gbHandle_ == null)
			{
				GbHandle = new Handle();
			}
			GbHandle.MergeFrom(other.GbHandle);
		}
		baseAffixes_.Add(other.baseAffixes_);
		if (other.rareItemName_ != null)
		{
			if (rareItemName_ == null)
			{
				RareItemName = new RareItemName();
			}
			RareItemName.MergeFrom(other.RareItemName);
		}
		if (other.HasDeprecatedEnchantAffix)
		{
			DeprecatedEnchantAffix = other.DeprecatedEnchantAffix;
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
		}
		if (other.HasDurability)
		{
			Durability = other.Durability;
		}
		if (other.HasStackSize)
		{
			StackSize = other.StackSize;
		}
		if (other.HasDyeType)
		{
			DyeType = other.DyeType;
		}
		if (other.HasItemQualityLevel)
		{
			ItemQualityLevel = other.ItemQualityLevel;
		}
		if (other.HasItemBindingLevel)
		{
			ItemBindingLevel = other.ItemBindingLevel;
		}
		if (other.HasMaxDurability)
		{
			MaxDurability = other.MaxDurability;
		}
		contents_.Add(other.contents_);
		if (other.HasItemUnlockTimestamp)
		{
			ItemUnlockTimestamp = other.ItemUnlockTimestamp;
		}
		if (other.HasDeprecatedEnchantRangeVal)
		{
			DeprecatedEnchantRangeVal = other.DeprecatedEnchantRangeVal;
		}
		if (other.HasLegendaryItemLevel)
		{
			LegendaryItemLevel = other.LegendaryItemLevel;
		}
		if (other.HasTransmogGbid)
		{
			TransmogGbid = other.TransmogGbid;
		}
		if (other.HasSeasonCreated)
		{
			SeasonCreated = other.SeasonCreated;
		}
		if (other.HasMaxDurabilityOriginal)
		{
			MaxDurabilityOriginal = other.MaxDurabilityOriginal;
		}
		if (other.HasEnchantedAffixOld)
		{
			EnchantedAffixOld = other.EnchantedAffixOld;
		}
		if (other.HasEnchantedAffixNew)
		{
			EnchantedAffixNew = other.EnchantedAffixNew;
		}
		if (other.HasLegendaryBaseItemGbid)
		{
			LegendaryBaseItemGbid = other.LegendaryBaseItemGbid;
		}
		if (other.HasEnchantedAffixSeed)
		{
			EnchantedAffixSeed = other.EnchantedAffixSeed;
		}
		if (other.HasEnchantedAffixCount)
		{
			EnchantedAffixCount = other.EnchantedAffixCount;
		}
		tradeAccountId_.Add(other.tradeAccountId_);
		if (other.HasTradeTicksLeft)
		{
			TradeTicksLeft = other.TradeTicksLeft;
		}
		if (other.HasJewelRank)
		{
			JewelRank = other.JewelRank;
		}
		if (other.HasConsoleMaxLevel)
		{
			ConsoleMaxLevel = other.ConsoleMaxLevel;
		}
		if (other.HasConsolePromoItem)
		{
			ConsolePromoItem = other.ConsolePromoItem;
		}
		if (other.HasHardcore)
		{
			Hardcore = other.Hardcore;
		}
		if (other.HasDeprecatedCraftedItemLevel)
		{
			DeprecatedCraftedItemLevel = other.DeprecatedCraftedItemLevel;
		}
		if (other.HasCubeEnchantedGemType)
		{
			CubeEnchantedGemType = other.CubeEnchantedGemType;
		}
		if (other.HasCubeEnchantedGemRank)
		{
			CubeEnchantedGemRank = other.CubeEnchantedGemRank;
		}
		unlockableRandomAffixProperties_.Add(other.unlockableRandomAffixProperties_);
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
				Seed = input.ReadUInt32();
				break;
			case 18u:
				if (gbHandle_ == null)
				{
					GbHandle = new Handle();
				}
				input.ReadMessage(GbHandle);
				break;
			case 26u:
			case 29u:
				baseAffixes_.AddEntriesFrom(ref input, _repeated_baseAffixes_codec);
				break;
			case 34u:
				if (rareItemName_ == null)
				{
					RareItemName = new RareItemName();
				}
				input.ReadMessage(RareItemName);
				break;
			case 45u:
				DeprecatedEnchantAffix = input.ReadSFixed32();
				break;
			case 48u:
				Flags = input.ReadUInt32();
				break;
			case 56u:
				Durability = input.ReadUInt32();
				break;
			case 64u:
				StackSize = input.ReadUInt64();
				break;
			case 72u:
				DyeType = input.ReadUInt32();
				break;
			case 80u:
				ItemQualityLevel = input.ReadSInt32();
				break;
			case 88u:
				ItemBindingLevel = input.ReadSInt32();
				break;
			case 96u:
				MaxDurability = input.ReadUInt32();
				break;
			case 106u:
				contents_.AddEntriesFrom(ref input, _repeated_contents_codec);
				break;
			case 112u:
				ItemUnlockTimestamp = input.ReadUInt64();
				break;
			case 120u:
				DeprecatedEnchantRangeVal = input.ReadUInt32();
				break;
			case 128u:
				LegendaryItemLevel = input.ReadUInt32();
				break;
			case 141u:
				TransmogGbid = input.ReadSFixed32();
				break;
			case 144u:
				SeasonCreated = input.ReadUInt32();
				break;
			case 152u:
				MaxDurabilityOriginal = input.ReadUInt32();
				break;
			case 165u:
				EnchantedAffixOld = input.ReadSFixed32();
				break;
			case 173u:
				EnchantedAffixNew = input.ReadSFixed32();
				break;
			case 181u:
				LegendaryBaseItemGbid = input.ReadSFixed32();
				break;
			case 184u:
				EnchantedAffixSeed = input.ReadUInt32();
				break;
			case 192u:
				EnchantedAffixCount = input.ReadUInt32();
				break;
			case 200u:
			case 202u:
				tradeAccountId_.AddEntriesFrom(ref input, _repeated_tradeAccountId_codec);
				break;
			case 208u:
				TradeTicksLeft = input.ReadUInt32();
				break;
			case 216u:
				JewelRank = input.ReadSInt32();
				break;
			case 224u:
				ConsoleMaxLevel = input.ReadUInt32();
				break;
			case 232u:
				ConsolePromoItem = input.ReadBool();
				break;
			case 240u:
				Hardcore = input.ReadBool();
				break;
			case 248u:
				DeprecatedCraftedItemLevel = input.ReadUInt32();
				break;
			case 256u:
				CubeEnchantedGemType = input.ReadUInt32();
				break;
			case 264u:
				CubeEnchantedGemRank = input.ReadSInt32();
				break;
			case 274u:
				unlockableRandomAffixProperties_.AddEntriesFrom(ref input, _repeated_unlockableRandomAffixProperties_codec);
				break;
			}
		}
	}
}
