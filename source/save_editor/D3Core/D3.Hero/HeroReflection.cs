using System;
using D3.AttributeSerializer;
using D3.GameBalance;
using D3.Hireling;
using D3.Items;
using D3.OnlineService;
using D3.Profile;
using Google.Protobuf.Reflection;

namespace D3.Hero;

public static class HeroReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static HeroReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CgpIZXJvLnByb3RvEgdEMy5IZXJvGhlBdHRyaWJ1dGVTZXJpYWxpemVyLnBy" + "b3RvGg5IaXJlbGluZy5wcm90bxoLSXRlbXMucHJvdG8aE09ubGluZVNlcnZp" + "Y2UucHJvdG8aEEhlcm9Db21tb24ucHJvdG8aDVByb2ZpbGUucHJvdG8aEUdh" + "bWVCYWxhbmNlLnByb3RvIsIGCgZEaWdlc3QSDwoHdmVyc2lvbhgBIAIoDRIr" + "CgdoZXJvX2lkGAIgAigLMhouRDMuT25saW5lU2VydmljZS5FbnRpdHlJZBIR" + "CgloZXJvX25hbWUYAyABKAkSEgoKZ2JpZF9jbGFzcxgEIAIoDxINCgVsZXZl" + "bBgFIAIoERIUCgxwbGF5ZXJfZmxhZ3MYBiACKA0SMgoQdmlzdWFsX2VxdWlw" + "bWVudBgHIAIoCzIYLkQzLkhlcm8uVmlzdWFsRXF1aXBtZW50EjEKDXF1ZXN0" + "X2hpc3RvcnkYCCADKAsyGi5EMy5IZXJvLlF1ZXN0SGlzdG9yeUVudHJ5EhcK" + "D2xhc3RfcGxheWVkX2FjdBgJIAIoERIcChRoaWdoZXN0X3VubG9ja2VkX2Fj" + "dBgKIAIoERIpCiFsYXN0X3BsYXllZF9kaWZmaWN1bHR5X2RlcHJlY2F0ZWQY" + "CyABKBESLgomaGlnaGVzdF91bmxvY2tlZF9kaWZmaWN1bHR5X2RlcHJlY2F0" + "ZWQYDCABKBESGQoRbGFzdF9wbGF5ZWRfcXVlc3QYDSACKA8SHgoWbGFzdF9w" + "bGF5ZWRfcXVlc3Rfc3RlcBgOIAIoERIWCgt0aW1lX3BsYXllZBgPIAIoDToB" + "MBIzCidoaWdoZXN0X2NvbXBsZXRlZF9kaWZmaWN1bHR5X2RlcHJlY2F0ZWQY" + "ECABKBE6Ai0xEhMKC2NyZWF0ZV90aW1lGBEgASgNEhgKEGxhc3RfcGxheWVk" + "X3RpbWUYEiABKA0SEwoLZGVsZXRlX3RpbWUYEyABKA0SJgobaGlnaGVzdF9z" + "b2xvX3JpZnRfY29tcGxldGVkGBkgASgNOgEwEhwKFGRlcHJlY2F0ZWRfYWx0" + "X2xldmVsGBQgASgREhAKCHB2cF9yYW5rGBUgASgREhkKDnNlYXNvbl9jcmVh" + "dGVkGBYgASgNOgEwEiYKG2xhc3RfcGxheWVkX21vZGVfZGVwcmVjYXRlZBgX" + "IAEoDToBMBI0ChBvcmlnaW5hbF9oZXJvX2lkGBggASgLMhouRDMuT25saW5l" + "U2VydmljZS5FbnRpdHlJZBIYCg1wbGF5ZXJfZmxhZ3MyGBogASgNOgEwIvAC" + "CghEaWdlc3RVSRIXCg9sYXN0X3BsYXllZF9hY3QYASACKBESHAoUaGlnaGVz" + "dF91bmxvY2tlZF9hY3QYAiACKBESKQohbGFzdF9wbGF5ZWRfZGlmZmljdWx0" + "eV9kZXByZWNhdGVkGAMgASgREi4KJmhpZ2hlc3RfdW5sb2NrZWRfZGlmZmlj" + "dWx0eV9kZXByZWNhdGVkGAQgASgREhkKEWxhc3RfcGxheWVkX3F1ZXN0GAUg" + "AigPEh4KFmxhc3RfcGxheWVkX3F1ZXN0X3N0ZXAYBiACKBESFgoLdGltZV9w" + "bGF5ZWQYByACKA06ATASLwonaGlnaGVzdF9jb21wbGV0ZWRfZGlmZmljdWx0" + "eV9kZXByZWNhdGVkGAggASgREiYKG2xhc3RfcGxheWVkX21vZGVfZGVwcmVj" + "YXRlZBgJIAEoDToBMBImChtoaWdoZXN0X3NvbG9fcmlmdF9jb21wbGV0ZWQY" + "CiABKA06ATAipQUKCVNhdmVkRGF0YRIWCgt0aW1lX3BsYXllZBgBIAIoDToB" + "MBIeChNhY3RpdmF0ZWRfd2F5cG9pbnRzGAIgAigNOgEwEjMKE2hpcmVsaW5n" + "X3NhdmVkX2RhdGEYAyACKAsyFi5EMy5IaXJlbGluZy5TYXZlZERhdGESGgoP" + "bGFzdF9sZXZlbF90aW1lGAQgAigNOgEwEjgKDGxlYXJuZWRfbG9yZRgFIAIo" + "CzIiLkQzLkdhbWVCYWxhbmNlLkJpdFBhY2tlZEdiaWRBcnJheRI4ChNzYXZl" + "ZF9jb252ZXJzYXRpb25zGAYgAigLMhsuRDMuSGVyby5TYXZlZENvbnZlcnNh" + "dGlvbnMSEgoKc25vX3RyYWl0cxgHIAMoDxIwCgpzYXZlX3BvaW50GAggAigL" + "MhwuRDMuSGVyby5TYXZlUG9pbnREYXRhX1Byb3RvEh4KEmdiaWRfcG90aW9u" + "X2J1dHRvbhgJIAIoDzoCLTESLQoNYWN0aXZlX3NraWxscxgKIAMoCzIWLkQz" + "Lkhlcm8uU2tpbGxXaXRoUnVuZRIgChhza2lsbF9zbG90X2V2ZXJfYXNzaWdu" + "ZWQYCyACKAwSGAoNc2tpbGxfdmVyc2lvbhgMIAIoDToBMBIXCg9ib3NzX2tp" + "bGxfZmxhZ3MYDSADKA0SFgoLZXZlbnRfZmxhZ3MYDiABKA06ATASHAoRc2tp" + "bGxfa2l0X3ZlcnNpb24YDyABKA06ATASMgoScG90aW9uX2J1dHRvbl9pdGVt" + "GBAgASgLMhYuRDMuSGVyby5TYXZlZEl0ZW1MaW5rEigKHG1haW5fcXVlc3Rf" + "aGFuZGljYXBfc25hcHNob3QYESABKAU6Ai0xEh0KFWdiaWRfbGVnZW5kYXJ5" + "X3Bvd2VycxgSIAMoDyLFAwoPU2F2ZWREZWZpbml0aW9uEg8KB3ZlcnNpb24Y" + "ASACKA0SHwoGZGlnZXN0GAIgASgLMg8uRDMuSGVyby5EaWdlc3QSQQoQc2F2" + "ZWRfYXR0cmlidXRlcxgDIAIoCzInLkQzLkF0dHJpYnV0ZVNlcmlhbGl6ZXIu" + "U2F2ZWRBdHRyaWJ1dGVzEiYKCnNhdmVkX2RhdGEYBCABKAsyEi5EMy5IZXJv" + "LlNhdmVkRGF0YRIoCgtzYXZlZF9xdWVzdBgFIAMoCzITLkQzLkhlcm8uU2F2" + "ZWRRdWVzdBIhCgVpdGVtcxgGIAEoCzISLkQzLkl0ZW1zLkl0ZW1MaXN0Ej4K" + "FHF1ZXN0X3Jld2FyZF9oaXN0b3J5GAcgAygLMiAuRDMuSGVyby5RdWVzdFJl" + "d2FyZEhpc3RvcnlFbnRyeRIdChVhY2NlcHRlZF9saWNlbnNlX2JpdHMYCCAB" + "KAQSKgoMY29uc29sZV9kYXRhGAogASgLMhQuRDMuSGVyby5Db25zb2xlRGF0" + "YRI9ChZlcXVpcG1lbnRfbWFuYWdlcl9kYXRhGAsgASgLMh0uRDMuSGVyby5F" + "cXVpcG1lbnRNYW5hZ2VyRGF0YSIuCgpEaWdlc3RMaXN0EiAKB2RpZ2VzdHMY" + "ASADKAsyDy5EMy5IZXJvLkRpZ2VzdCJQChJCYXNpY0F0dHJpYnV0ZUxpc3QS" + "OgoKYXR0cmlidXRlcxgBIAMoCzImLkQzLkF0dHJpYnV0ZVNlcmlhbGl6ZXIu" + "U2F2ZWRBdHRyaWJ1dGUiagoXQ29uc29sZVJhbmRvbVZlbmRvclNlZWQSFQoN" + "aXRlbV9zbG90X2tleRgBIAIoERIYChByYW5kb21faXRlbV9zZWVkGAIgAigR" + "Eh4KEXJhbmRvbV9pdGVtX2NhcnJ5GAMgASgROgM2NjYiYwobQ29uc29sZVJh" + "bmRvbVZlbmRvclNlZWRMaXN0EkQKGmNvbnNvbGVfcmFuZG9tX3ZlbmRvcl9z" + "ZWVkGAEgAygLMiAuRDMuSGVyby5Db25zb2xlUmFuZG9tVmVuZG9yU2VlZCLm" + "AQoLQ29uc29sZURhdGESLQoMaGVyb19wcm9maWxlGAEgASgLMhcuRDMuUHJv" + "ZmlsZS5IZXJvUHJvZmlsZRIfChRsYXN0X3BsYXllZF9oYW5kaWNhcBgCIAEo" + "EToBMhITCgtraWxsZXJfbmFtZRgDIAEoCRImCh5sYXN0X3BsYXllZF9hZHZl" + "bnR1cmVfbW9kZV9hY3QYBCABKBESSgoccmFuZG9tX2l0ZW1fdmVuZG9yX3Nl" + "ZWRfbGlzdBgFIAEoCzIkLkQzLkhlcm8uQ29uc29sZVJhbmRvbVZlbmRvclNl" + "ZWRMaXN0"), new FileDescriptor[7]
		{
			AttributeSerializerReflection.Descriptor,
			HirelingReflection.Descriptor,
			ItemsReflection.Descriptor,
			OnlineServiceReflection.Descriptor,
			HeroCommonReflection.Descriptor,
			ProfileReflection.Descriptor,
			GameBalanceReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[9]
		{
			new GeneratedClrTypeInfo(typeof(Digest), Digest.Parser, new string[26]
			{
				"Version", "HeroId", "HeroName", "GbidClass", "Level", "PlayerFlags", "VisualEquipment", "QuestHistory", "LastPlayedAct", "HighestUnlockedAct",
				"LastPlayedDifficultyDeprecated", "HighestUnlockedDifficultyDeprecated", "LastPlayedQuest", "LastPlayedQuestStep", "TimePlayed", "HighestCompletedDifficultyDeprecated", "CreateTime", "LastPlayedTime", "DeleteTime", "HighestSoloRiftCompleted",
				"DeprecatedAltLevel", "PvpRank", "SeasonCreated", "LastPlayedModeDeprecated", "OriginalHeroId", "PlayerFlags2"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DigestUI), DigestUI.Parser, new string[10] { "LastPlayedAct", "HighestUnlockedAct", "LastPlayedDifficultyDeprecated", "HighestUnlockedDifficultyDeprecated", "LastPlayedQuest", "LastPlayedQuestStep", "TimePlayed", "HighestCompletedDifficultyDeprecated", "LastPlayedModeDeprecated", "HighestSoloRiftCompleted" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedData), SavedData.Parser, new string[18]
			{
				"TimePlayed", "ActivatedWaypoints", "HirelingSavedData", "LastLevelTime", "LearnedLore", "SavedConversations", "SnoTraits", "SavePoint", "GbidPotionButton", "ActiveSkills",
				"SkillSlotEverAssigned", "SkillVersion", "BossKillFlags", "EventFlags", "SkillKitVersion", "PotionButtonItem", "MainQuestHandicapSnapshot", "GbidLegendaryPowers"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedDefinition), SavedDefinition.Parser, new string[10] { "Version", "Digest", "SavedAttributes", "SavedData", "SavedQuest", "Items", "QuestRewardHistory", "AcceptedLicenseBits", "ConsoleData", "EquipmentManagerData" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DigestList), DigestList.Parser, new string[1] { "Digests" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BasicAttributeList), BasicAttributeList.Parser, new string[1] { "Attributes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleRandomVendorSeed), ConsoleRandomVendorSeed.Parser, new string[3] { "ItemSlotKey", "RandomItemSeed", "RandomItemCarry" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleRandomVendorSeedList), ConsoleRandomVendorSeedList.Parser, new string[1] { "ConsoleRandomVendorSeed" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleData), ConsoleData.Parser, new string[5] { "HeroProfile", "LastPlayedHandicap", "KillerName", "LastPlayedAdventureModeAct", "RandomItemVendorSeedList" }, null, null, null, null)
		}));
	}
}
