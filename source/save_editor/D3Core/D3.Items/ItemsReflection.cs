using System;
using D3.GameBalance;
using D3.OnlineService;
using Google.Protobuf.Reflection;

namespace D3.Items;

public static class ItemsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CgtJdGVtcy5wcm90bxIIRDMuSXRlbXMaEUdhbWVCYWxhbmNlLnByb3RvGhNP" + "bmxpbmVTZXJ2aWNlLnByb3RvIp4BCgxSYXJlSXRlbU5hbWUSIgoTaXRlbV9u" + "YW1lX2lzX3ByZWZpeBgBIAIoCDoFZmFsc2USIQoVc25vX2FmZml4X3N0cmlu" + "Z19saXN0GAIgAigPOgItMRIjChdhZmZpeF9zdHJpbmdfbGlzdF9pbmRleBgD" + "IAIoEToCLTESIgoWaXRlbV9zdHJpbmdfbGlzdF9pbmRleBgEIAIoEToCLTEi" + "RQofVW5sb2NrYWJsZVJhbmRvbUFmZml4UHJvcGVydGllcxINCgVhZmZpeBgB" + "IAIoDxITCgt1bmxvY2tfcmFuaxgCIAIoBSLqCAoJR2VuZXJhdG9yEg8KBHNl" + "ZWQYASACKA06ATASKQoJZ2JfaGFuZGxlGAIgAigLMhYuRDMuR2FtZUJhbGFu" + "Y2UuSGFuZGxlEhQKDGJhc2VfYWZmaXhlcxgDIAMoDxIuCg5yYXJlX2l0ZW1f" + "bmFtZRgEIAEoCzIWLkQzLkl0ZW1zLlJhcmVJdGVtTmFtZRIkChhkZXByZWNh" + "dGVkX2VuY2hhbnRfYWZmaXgYBSABKA86Ai0xEhAKBWZsYWdzGAYgAigNOgEw" + "EhIKCmR1cmFiaWxpdHkYByACKA0SEgoKc3RhY2tfc2l6ZRgIIAIoBBITCghk" + "eWVfdHlwZRgJIAEoDToBMBIdChJpdGVtX3F1YWxpdHlfbGV2ZWwYCiABKBE6" + "ATESHQoSaXRlbV9iaW5kaW5nX2xldmVsGAsgASgROgEwEhkKDm1heF9kdXJh" + "YmlsaXR5GAwgASgNOgEwEi0KCGNvbnRlbnRzGA0gAygLMhsuRDMuSXRlbXMu" + "RW1iZWRkZWRHZW5lcmF0b3ISIAoVaXRlbV91bmxvY2tfdGltZXN0YW1wGA4g" + "ASgEOgEwEicKHGRlcHJlY2F0ZWRfZW5jaGFudF9yYW5nZV92YWwYDyABKA06" + "ATASHwoUbGVnZW5kYXJ5X2l0ZW1fbGV2ZWwYECABKA06ATASGQoNdHJhbnNt" + "b2dfZ2JpZBgRIAEoDzoCLTESGQoOc2Vhc29uX2NyZWF0ZWQYEiABKA06ATAS" + "IgoXbWF4X2R1cmFiaWxpdHlfb3JpZ2luYWwYEyABKA06ATASHwoTZW5jaGFu" + "dGVkX2FmZml4X29sZBgUIAEoDzoCLTESHwoTZW5jaGFudGVkX2FmZml4X25l" + "dxgVIAEoDzoCLTESJAoYbGVnZW5kYXJ5X2Jhc2VfaXRlbV9nYmlkGBYgASgP" + "OgItMRIfChRlbmNoYW50ZWRfYWZmaXhfc2VlZBgXIAEoDToBMBIgChVlbmNo" + "YW50ZWRfYWZmaXhfY291bnQYGCABKA06ATASGAoQdHJhZGVfYWNjb3VudF9p" + "ZBgZIAMoBBIbChB0cmFkZV90aWNrc19sZWZ0GBogASgNOgEwEhUKCmpld2Vs" + "X3JhbmsYGyABKBE6ATASGQoRY29uc29sZV9tYXhfbGV2ZWwYHCABKA0SIQoS" + "Y29uc29sZV9wcm9tb19pdGVtGB0gASgIOgVmYWxzZRIXCghoYXJkY29yZRge" + "IAEoCDoFZmFsc2USKAodZGVwcmVjYXRlZF9jcmFmdGVkX2l0ZW1fbGV2ZWwY" + "HyABKA06ATASIgoXY3ViZV9lbmNoYW50ZWRfZ2VtX3R5cGUYICABKA06ATAS" + "IwoXY3ViZV9lbmNoYW50ZWRfZ2VtX3JhbmsYISABKBE6Ai0xElUKInVubG9j" + "a2FibGVfcmFuZG9tX2FmZml4X3Byb3BlcnRpZXMYIiADKAsyKS5EMy5JdGVt" + "cy5VbmxvY2thYmxlUmFuZG9tQWZmaXhQcm9wZXJ0aWVzIjgKDUdlbmVyYXRv" + "ckxpc3QSJwoKZ2VuZXJhdG9ycxgBIAMoCzITLkQzLkl0ZW1zLkdlbmVyYXRv" + "ciJhChFFbWJlZGRlZEdlbmVyYXRvchIkCgJpZBgBIAIoCzIYLkQzLk9ubGlu" + "ZVNlcnZpY2UuSXRlbUlkEiYKCWdlbmVyYXRvchgCIAIoCzITLkQzLkl0ZW1z" + "LkdlbmVyYXRvciJOCg5GcmllbmRHaWZ0SW5mbxIeChNpZF9mcmllbmRfcmVj" + "aXBpZW50GAEgAigEOgEwEhwKDnJlY2lwaWVudF9uYW1lGAIgAigJOgROT05F" + "Is4CCglTYXZlZEl0ZW0SJAoCaWQYASACKAsyGC5EMy5PbmxpbmVTZXJ2aWNl" + "Lkl0ZW1JZBIzCg9vd25lcl9lbnRpdHlfaWQYAiABKAsyGi5EMy5PbmxpbmVT" + "ZXJ2aWNlLkVudGl0eUlkEisKCXNvY2tldF9pZBgDIAEoCzIYLkQzLk9ubGlu" + "ZVNlcnZpY2UuSXRlbUlkEhYKDmhpcmVsaW5nX2NsYXNzGAQgAigREhEKCWl0" + "ZW1fc2xvdBgFIAIoERIUCgxzcXVhcmVfaW5kZXgYBiACKBESHAoRdXNlZF9z" + "b2NrZXRfY291bnQYByACKA06ATASJgoJZ2VuZXJhdG9yGAggASgLMhMuRDMu" + "SXRlbXMuR2VuZXJhdG9yEjIKEGZyaWVuZF9naWZ0X2luZm8YCSABKAsyGC5E" + "My5JdGVtcy5GcmllbmRHaWZ0SW5mbyIuCghJdGVtTGlzdBIiCgVpdGVtcxgB" + "IAMoCzITLkQzLkl0ZW1zLlNhdmVkSXRlbSI0Cg9NYWlsQXR0YWNobWVudHMS" + "IQoFaXRlbXMYASABKAsyEi5EMy5JdGVtcy5JdGVtTGlzdCK5AgoETWFpbBIu" + "CgphY2NvdW50X3RvGAEgAigLMhouRDMuT25saW5lU2VydmljZS5FbnRpdHlJ" + "ZBIwCgxhY2NvdW50X2Zyb20YAiACKAsyGi5EMy5PbmxpbmVTZXJ2aWNlLkVu" + "dGl0eUlkEg8KB21haWxfaWQYAyACKAQSDQoFdGl0bGUYBCABKAkSDAoEYm9k" + "eRgFIAEoCRIOCgZzdGF0dXMYBiABKA0SEQoJc2VuZF90aW1lGAcgASgNEi4K" + "C2F0dGFjaG1lbnRzGAggASgLMhkuRDMuSXRlbXMuTWFpbEF0dGFjaG1lbnRz" + "EhQKDHBhcnRpdGlvbl9pZBgJIAEoDRIWCg5zZWFzb25fY3JlYXRlZBgKIAEo" + "DRIRCglleHBpcmVfYXQYCyABKAQSDQoFZmxhZ3MYDCABKA0iJgoFTWFpbHMS" + "HQoFbWFpbHMYASADKAsyDi5EMy5JdGVtcy5NYWlsImcKDEN1cnJlbmN5RGF0" + "YRIXCg9nYmlkX2RlcHJlY2F0ZWQYASABKA8SEAoFY291bnQYAiACKAM6ATAS" + "DQoCaWQYAyABKA06ATASHQoSZGF0YV9wZXJzaXN0X2ZsYWdzGAQgASgNOgEw" + "Ij0KEUN1cnJlbmN5U2F2ZWREYXRhEigKCGN1cnJlbmN5GAEgAygLMhYuRDMu" + "SXRlbXMuQ3VycmVuY3lEYXRh"), new FileDescriptor[2]
		{
			GameBalanceReflection.Descriptor,
			OnlineServiceReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[13]
		{
			new GeneratedClrTypeInfo(typeof(RareItemName), RareItemName.Parser, new string[4] { "ItemNameIsPrefix", "SnoAffixStringList", "AffixStringListIndex", "ItemStringListIndex" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(UnlockableRandomAffixProperties), UnlockableRandomAffixProperties.Parser, new string[2] { "Affix", "UnlockRank" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Generator), Generator.Parser, new string[34]
			{
				"Seed", "GbHandle", "BaseAffixes", "RareItemName", "DeprecatedEnchantAffix", "Flags", "Durability", "StackSize", "DyeType", "ItemQualityLevel",
				"ItemBindingLevel", "MaxDurability", "Contents", "ItemUnlockTimestamp", "DeprecatedEnchantRangeVal", "LegendaryItemLevel", "TransmogGbid", "SeasonCreated", "MaxDurabilityOriginal", "EnchantedAffixOld",
				"EnchantedAffixNew", "LegendaryBaseItemGbid", "EnchantedAffixSeed", "EnchantedAffixCount", "TradeAccountId", "TradeTicksLeft", "JewelRank", "ConsoleMaxLevel", "ConsolePromoItem", "Hardcore",
				"DeprecatedCraftedItemLevel", "CubeEnchantedGemType", "CubeEnchantedGemRank", "UnlockableRandomAffixProperties"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GeneratorList), GeneratorList.Parser, new string[1] { "Generators" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(EmbeddedGenerator), EmbeddedGenerator.Parser, new string[2] { "Id", "Generator" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(FriendGiftInfo), FriendGiftInfo.Parser, new string[2] { "IdFriendRecipient", "RecipientName" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedItem), SavedItem.Parser, new string[9] { "Id", "OwnerEntityId", "SocketId", "HirelingClass", "ItemSlot", "SquareIndex", "UsedSocketCount", "Generator", "FriendGiftInfo" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ItemList), ItemList.Parser, new string[1] { "Items" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MailAttachments), MailAttachments.Parser, new string[1] { "Items" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Mail), Mail.Parser, new string[12]
			{
				"AccountTo", "AccountFrom", "MailId", "Title", "Body", "Status", "SendTime", "Attachments", "PartitionId", "SeasonCreated",
				"ExpireAt", "Flags"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Mails), Mails.Parser, new string[1] { "Mails_" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CurrencyData), CurrencyData.Parser, new string[4] { "GbidDeprecated", "Count", "Id", "DataPersistFlags" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CurrencySavedData), CurrencySavedData.Parser, new string[1] { "Currency" }, null, null, null, null)
		}));
	}
}
