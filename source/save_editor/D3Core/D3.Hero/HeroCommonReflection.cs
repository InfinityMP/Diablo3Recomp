using System;
using Google.Protobuf.Reflection;

namespace D3.Hero;

public static class HeroCommonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static HeroCommonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChBIZXJvQ29tbW9uLnByb3RvEgdEMy5IZXJvImoKClZpc3VhbEl0ZW0SEAoE" + "Z2JpZBgBIAEoDzoCLTESEwoIZHllX3R5cGUYAiABKBE6ATASGwoQaXRlbV9l" + "ZmZlY3RfdHlwZRgDIAEoEToBMBIYCgxlZmZlY3RfbGV2ZWwYBCABKBE6Ai0x" + "IiYKElZpc3VhbENvc21ldGljSXRlbRIQCgRnYmlkGAEgASgPOgItMSJvCg9W" + "aXN1YWxFcXVpcG1lbnQSKAoLdmlzdWFsX2l0ZW0YASADKAsyEy5EMy5IZXJv" + "LlZpc3VhbEl0ZW0SMgoNY29zbWV0aWNfaXRlbRgCIAMoCzIbLkQzLkhlcm8u" + "VmlzdWFsQ29zbWV0aWNJdGVtInMKEVF1ZXN0SGlzdG9yeUVudHJ5EhUKCXNu" + "b19xdWVzdBgBIAIoDzoCLTESIAoVZGlmZmljdWx0eV9kZXByZWNhdGVkGAIg" + "ASgROgEwEiUKGWhpZ2hlc3RfcGxheWVkX3F1ZXN0X3N0ZXAYAyABKBE6Ai0z" + "IoUBChdRdWVzdFJld2FyZEhpc3RvcnlFbnRyeRIVCglzbm9fcXVlc3QYASAC" + "KA86Ai0xEhQKCHN0ZXBfdWlkGAIgAigROgItMRIgChVkaWZmaWN1bHR5X2Rl" + "cHJlY2F0ZWQYAyABKBE6ATASGwoQZGlmZmljdWx0eV9mbGFncxgEIAEoDToB" + "MCKlAQoKU2F2ZWRRdWVzdBIVCglzbm9fcXVlc3QYASACKA86Ai0xEiAKFWRp" + "ZmZpY3VsdHlfZGVwcmVjYXRlZBgCIAEoEToBMBIcChBjdXJyZW50X3N0ZXBf" + "dWlkGAMgAigROgItMRIbCg9vYmplY3RpdmVfc3RhdGUYBCADKBFCAhABEiMK" + "F2ZhaWx1cmVfY29uZGl0aW9uX3N0YXRlGAUgAygRQgIQASKrAQoSU2F2ZWRD" + "b252ZXJzYXRpb25zEiUKHXBsYXllZF9jb252ZXJzYXRpb25zX2JpdGZpZWxk" + "GAEgAigMEh8KF3Nub19zYXZlZF9jb252ZXJzYXRpb25zGAIgAygPEigKIHNu" + "b19zYXZlZF9jb252ZXJzYXRpb25zX2JpdGZpZWxkGAMgASgMEiMKG2JpdGZp" + "ZWxkX2xlYWRpbmdfbnVsbF9ieXRlcxgEIAEoBSJlChNTYXZlUG9pbnREYXRh" + "X1Byb3RvEhUKCXNub193b3JsZBgBIAIoDzoCLTESHAoQc2F2ZXBvaW50X251" + "bWJlchgCIAIoEToCLTESGQoOY3JlYXRlc19wb3J0YWwYAyACKA06ATAiPQoN" + "U2tpbGxXaXRoUnVuZRIVCglzbm9fc2tpbGwYASACKA86Ai0xEhUKCXJ1bmVf" + "dHlwZRgCIAEoEToCLTEiLQoNU2F2ZWRJdGVtTGluaxINCgF4GAEgAigROgIt" + "MRINCgF5GAIgAigROgItMSI2CgpUaW1lc3RhbXBzEhMKC2NyZWF0ZV90aW1l" + "GAEgAigSEhMKC2RlbGV0ZV90aW1lGAIgASgSIhgKCE5hbWVUZXh0EgwKBG5h" + "bWUYASACKAkiRQoQUXVlc3RIaXN0b3J5TGlzdBIxCg1xdWVzdF9oaXN0b3J5" + "GAEgAygLMhouRDMuSGVyby5RdWVzdEhpc3RvcnlFbnRyeSI7Cg5TYXZlZFF1" + "ZXN0TGlzdBIpCgxzYXZlZF9xdWVzdHMYASADKAsyEy5EMy5IZXJvLlNhdmVk" + "UXVlc3QiWAoWUXVlc3RSZXdhcmRIaXN0b3J5TGlzdBI+ChRxdWVzdF9yZXdh" + "cmRfaGlzdG9yeRgBIAMoCzIgLkQzLkhlcm8uUXVlc3RSZXdhcmRIaXN0b3J5" + "RW50cnkiUwoLTG9hZG91dEl0ZW0SEwoLaXRlbV9pZF9sb3cYASACKBASFAoM" + "Z2JpZF9zb2NrZXRzGAIgAygPEhkKEXNvdWxfc2hhcmRfaWRfbG93GAMgASgQ" + "IjkKDUxvYWRvdXRQb3Rpb24SEwoLaXRlbV9pZF9sb3cYASACKBASEwoLZ2Jp" + "ZF9wb3Rpb24YAiACKA8i6gEKB0xvYWRvdXQSLAoOZXF1aXBwZWRfaXRlbXMY" + "ASADKAsyFC5EMy5IZXJvLkxvYWRvdXRJdGVtEi0KDWFjdGl2ZV9za2lsbHMY" + "AiADKAsyFi5EMy5IZXJvLlNraWxsV2l0aFJ1bmUSEgoKc25vX3RyYWl0cxgD" + "IAMoDxIdChVnYmlkX2xlZ2VuZGFyeV9wb3dlcnMYBCADKA8SDAoEbmFtZRgF" + "IAEoCRIQCgh0YWJfaWNvbhgGIAEoERIvCg9lcXVpcHBlZF9wb3Rpb24YByAB" + "KAsyFi5EMy5IZXJvLkxvYWRvdXRQb3Rpb24iOgoURXF1aXBtZW50TWFuYWdl" + "ckRhdGESIgoIbG9hZG91dHMYASADKAsyEC5EMy5IZXJvLkxvYWRvdXQ="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[19]
		{
			new GeneratedClrTypeInfo(typeof(VisualItem), VisualItem.Parser, new string[4] { "Gbid", "DyeType", "ItemEffectType", "EffectLevel" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(VisualCosmeticItem), VisualCosmeticItem.Parser, new string[1] { "Gbid" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(VisualEquipment), VisualEquipment.Parser, new string[2] { "VisualItem", "CosmeticItem" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(QuestHistoryEntry), QuestHistoryEntry.Parser, new string[3] { "SnoQuest", "DifficultyDeprecated", "HighestPlayedQuestStep" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(QuestRewardHistoryEntry), QuestRewardHistoryEntry.Parser, new string[4] { "SnoQuest", "StepUid", "DifficultyDeprecated", "DifficultyFlags" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedQuest), SavedQuest.Parser, new string[5] { "SnoQuest", "DifficultyDeprecated", "CurrentStepUid", "ObjectiveState", "FailureConditionState" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedConversations), SavedConversations.Parser, new string[4] { "PlayedConversationsBitfield", "SnoSavedConversations", "SnoSavedConversationsBitfield", "BitfieldLeadingNullBytes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavePointData_Proto), SavePointData_Proto.Parser, new string[3] { "SnoWorld", "SavepointNumber", "CreatesPortal" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SkillWithRune), SkillWithRune.Parser, new string[2] { "SnoSkill", "RuneType" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedItemLink), SavedItemLink.Parser, new string[2] { "X", "Y" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Timestamps), Timestamps.Parser, new string[2] { "CreateTime", "DeleteTime" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(NameText), NameText.Parser, new string[1] { "Name" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(QuestHistoryList), QuestHistoryList.Parser, new string[1] { "QuestHistory" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedQuestList), SavedQuestList.Parser, new string[1] { "SavedQuests" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(QuestRewardHistoryList), QuestRewardHistoryList.Parser, new string[1] { "QuestRewardHistory" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(LoadoutItem), LoadoutItem.Parser, new string[3] { "ItemIdLow", "GbidSockets", "SoulShardIdLow" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(LoadoutPotion), LoadoutPotion.Parser, new string[2] { "ItemIdLow", "GbidPotion" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Loadout), Loadout.Parser, new string[7] { "EquippedItems", "ActiveSkills", "SnoTraits", "GbidLegendaryPowers", "Name", "TabIcon", "EquippedPotion" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(EquipmentManagerData), EquipmentManagerData.Parser, new string[1] { "Loadouts" }, null, null, null, null)
		}));
	}
}
