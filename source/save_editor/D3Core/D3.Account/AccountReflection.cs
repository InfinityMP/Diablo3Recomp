using System;
using D3.Achievements;
using D3.AttributeSerializer;
using D3.ChallengeRifts;
using D3.CosmeticItems;
using D3.GameBalance;
using D3.ItemCrafting;
using D3.Items;
using D3.OnlineService;
using Google.Protobuf.Reflection;

namespace D3.Account;

public static class AccountReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AccountReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1BY2NvdW50LnByb3RvEgpEMy5BY2NvdW50GhlBdHRyaWJ1dGVTZXJpYWxp" + "emVyLnByb3RvGhJBY2hpZXZlbWVudHMucHJvdG8aC0l0ZW1zLnByb3RvGhNP" + "bmxpbmVTZXJ2aWNlLnByb3RvGhJJdGVtQ3JhZnRpbmcucHJvdG8aE0Nvc21l" + "dGljSXRlbXMucHJvdG8aEUdhbWVCYWxhbmNlLnByb3RvGhRDaGFsbGVuZ2VS" + "aWZ0cy5wcm90byKXAgoTQmFubmVyQ29uZmlndXJhdGlvbhIXCgxiYW5uZXJf" + "c2hhcGUYASACKA06ATASFQoKc2lnaWxfbWFpbhgCIAIoDToBMBIXCgxzaWdp" + "bF9hY2NlbnQYAyACKA06ATASGAoNcGF0dGVybl9jb2xvchgEIAIoDToBMBIb" + "ChBiYWNrZ3JvdW5kX2NvbG9yGAUgAigNOgEwEhYKC3NpZ2lsX2NvbG9yGAYg" + "AigNOgEwEhoKD3NpZ2lsX3BsYWNlbWVudBgHIAIoDToBMBISCgdwYXR0ZXJu" + "GAggAigNOgEwEiAKEXVzZV9zaWdpbF92YXJpYW50GAkgAigIOgVmYWxzZRIW" + "CgtlcGljX2Jhbm5lchgKIAEoDToBMCLfBwoGRGlnZXN0Eg8KB3ZlcnNpb24Y" + "ASACKA0SNwoTbGFzdF9wbGF5ZWRfaGVyb19pZBgCIAIoCzIaLkQzLk9ubGlu" + "ZVNlcnZpY2UuRW50aXR5SWQSPQoUYmFubmVyX2NvbmZpZ3VyYXRpb24YAyAC" + "KAsyHy5EMy5BY2NvdW50LkJhbm5lckNvbmZpZ3VyYXRpb24SEAoFZmxhZ3MY" + "BCACKA06ATASFwoMcHZwX2Nvb2xkb3duGAUgASgEOgEwEhQKCXNlYXNvbl9p" + "ZBgHIAEoDToBMBITCghndWlsZF9pZBgIIAEoBDoBMBISCgphbHRfbGV2ZWxz" + "GAkgAygNEigKIHN0YXNoX3RhYnNfcmV3YXJkZWRfZnJvbV9zZWFzb25zGAog" + "ASgNEhUKDXJlYmlydGhzX3VzZWQYCyABKA0SFQoNcGF0Y2hfdmVyc2lvbhgM" + "IAEoCRJDChtjaGFsbGVuZ2VfcmlmdF9hY2NvdW50X2RhdGEYDSABKAsyHi5E" + "My5DaGFsbGVuZ2VSaWZ0cy5BY2NvdW50RGF0YRIbChNjb21wbGV0ZWRfc29s" + "b19yaWZ0GA4gASgIEhkKEWxhc3RfcHVibGlzaF90aW1lGA8gASgNIowECgVG" + "bGFncxIlCiFIQVJEQ09SRV9IRVJPX1VOTE9DS0VEX0RFUFJFQ0FURUQQARIm" + "CiJBRFZFTlRVUkVfTU9ERV9VTkxPQ0tFRF9ERVBSRUNBVEVEEAISHAoYUEFS" + "QUdPTl8xMDBfVkFOSUxMQV9GRUFUEAMSKQolTUFTVEVSX0RJRkZJQ1VMVFlf" + "VU5MT0NLRURfREVQUkVDQVRFRBAEEioKJlRPUk1FTlRfRElGRklDVUxUWV9V" + "TkxPQ0tFRF9ERVBSRUNBVEVEEAUSIgoeQURWRU5UVVJFX01PREVfVFVUT1JJ" + "QUxfUExBWUVEEAYSMgouSEFSRENPUkVfTUFTVEVSX0RJRkZJQ1VMVFlfVU5M" + "T0NLRURfREVQUkVDQVRFRBAHEjMKL0hBUkRDT1JFX1RPUk1FTlRfRElGRklD" + "VUxUWV9VTkxPQ0tFRF9ERVBSRUNBVEVEEAgSLworSEFSRENPUkVfQURWRU5U" + "VVJFX01PREVfVU5MT0NLRURfREVQUkVDQVRFRBAJEjUKMVRPUk1FTlRfRElG" + "RklDVUxUWV83X0FORF9PVkVSX1VOTE9DS0VEX0RFUFJFQ0FURUQQChI+CjpI" + "QVJEQ09SRV9UT1JNRU5UX0RJRkZJQ1VMVFlfN19BTkRfT1ZFUl9VTkxPQ0tF" + "RF9ERVBSRUNBVEVEEAsSCgoGQkFOTkVEEAwibQoaQ29uc29sZVJhbmRvbVRy" + "YW5zbXV0ZVNlZWQSFQoNaXRlbV9zbG90X2tleRgBIAIoERIYChByYW5kb21f" + "aXRlbV9zZWVkGAIgAigREh4KEXJhbmRvbV9pdGVtX2NhcnJ5GAMgASgROgM2" + "NjYibwoeQ29uc29sZVJhbmRvbVRyYW5zbXV0ZVNlZWRMaXN0Ek0KHWNvbnNv" + "bGVfcmFuZG9tX3RyYW5zbXV0ZV9zZWVkGAEgAygLMiYuRDMuQWNjb3VudC5D" + "b25zb2xlUmFuZG9tVHJhbnNtdXRlU2VlZCLlAgoUQ29uc29sZVBhcnRpdGlv" + "bkRhdGESJAocc2Vhc29uYWxfZ2lmdF9nYmlkc19yZWRlZW1lZBgBIAMoERJV" + "ChZzZWFzb25hbF9yb2xsb3Zlcl9pdGVtGAIgAygLMjUuRDMuQWNjb3VudC5D" + "b25zb2xlUGFydGl0aW9uRGF0YS5TZWFzb25hbFJvbGxvdmVySXRlbRJWCiJj" + "b25zb2xlX3JhbmRvbV90cmFuc211dGVfc2VlZF9saXN0GAMgASgLMiouRDMu" + "QWNjb3VudC5Db25zb2xlUmFuZG9tVHJhbnNtdXRlU2VlZExpc3QSKAogc2Vh" + "c29uYWxfZ2lmdF9nYmlkc19yZWRlZW1lZF9zZXQYBCADKA0aTgoUU2Vhc29u" + "YWxSb2xsb3Zlckl0ZW0SIQoEaXRlbRgBIAEoCzITLkQzLkl0ZW1zLlNhdmVk" + "SXRlbRITCgtjcmVhdGVfdGltZRgCIAEoDSLRAwoQQWNjb3VudFBhcnRpdGlv" + "bhIUCgxwYXJ0aXRpb25faWQYASACKAUSQQoQc2F2ZWRfYXR0cmlidXRlcxgC" + "IAIoCzInLkQzLkF0dHJpYnV0ZVNlcmlhbGl6ZXIuU2F2ZWRBdHRyaWJ1dGVz" + "EiEKBWl0ZW1zGAMgASgLMhIuRDMuSXRlbXMuSXRlbUxpc3QSNwoMY3JhZnRl" + "cl9kYXRhGAQgASgLMiEuRDMuSXRlbUNyYWZ0aW5nLkNyYWZ0ZXJTYXZlZERh" + "dGESNgoSZ29sZF9pZF9kZXByZWNhdGVkGAUgASgLMhouRDMuT25saW5lU2Vy" + "dmljZS5FbnRpdHlJZBITCgtzdGFzaF9pY29ucxgGIAEoDBIdChVhY2NlcHRl" + "ZF9saWNlbnNlX2JpdHMYByABKAQSFAoJYWx0X2xldmVsGAggASgNOgEwEjIK" + "DWN1cnJlbmN5X2RhdGEYCSABKAsyGy5EMy5JdGVtcy5DdXJyZW5jeVNhdmVk" + "RGF0YRIQCgVmbGFncxgKIAEoDToBMBJAChZjb25zb2xlX3BhcnRpdGlvbl9k" + "YXRhGAsgASgLMiAuRDMuQWNjb3VudC5Db25zb2xlUGFydGl0aW9uRGF0YSL5" + "CgoPU2F2ZWREZWZpbml0aW9uEg8KB3ZlcnNpb24YASACKA0SIgoGZGlnZXN0" + "GAIgASgLMhIuRDMuQWNjb3VudC5EaWdlc3QSQQoQc2F2ZWRfYXR0cmlidXRl" + "cxgDIAEoCzInLkQzLkF0dHJpYnV0ZVNlcmlhbGl6ZXIuU2F2ZWRBdHRyaWJ1" + "dGVzEhYKDnNlZW5fdHV0b3JpYWxzGAkgASgMEiYKHm51bV92b3RlX2tpY2tz" + "X3BhcnRpY2lwYXRlZF9pbhgKIAEoEBIgChhudW1fdm90ZV9raWNrc19pbml0" + "aWF0ZWQYCyABKBASIAoYbnVtX3B1YmxpY19nYW1lc19ub19raWNrGAwgASgQ" + "EhkKEXRpbWVzX3ZvdGVfa2lja2VkGA0gASgQEhYKC2NyZWF0ZV90aW1lGBMg" + "ASgNOgEwEiUKHW51bV9ncm91cHNfY3JlYXRlZF9kZXByZWNhdGVkGBYgASgN" + "EjAKCnBhcnRpdGlvbnMYFCADKAsyHC5EMy5BY2NvdW50LkFjY291bnRQYXJ0" + "aXRpb24SVQokZGVwcmVjYXRlZF9zYXZlZF9hdHRyaWJ1dGVzX2hhcmRjb3Jl" + "GAQgASgLMicuRDMuQXR0cmlidXRlU2VyaWFsaXplci5TYXZlZEF0dHJpYnV0" + "ZXMSQAokZGVwcmVjYXRlZF9ub3JtYWxfc2hhcmVkX3NhdmVkX2l0ZW1zGAUg" + "ASgLMhIuRDMuSXRlbXMuSXRlbUxpc3QSQgomZGVwcmVjYXRlZF9oYXJkY29y" + "ZV9zaGFyZWRfc2F2ZWRfaXRlbXMYBiABKAsyEi5EMy5JdGVtcy5JdGVtTGlz" + "dBJJCh5kZXByZWNhdGVkX2NyYWZ0ZXJfbm9ybWFsX2RhdGEYByABKAsyIS5E" + "My5JdGVtQ3JhZnRpbmcuQ3JhZnRlclNhdmVkRGF0YRJLCiBkZXByZWNhdGVk" + "X2NyYWZ0ZXJfaGFyZGNvcmVfZGF0YRgIIAEoCzIhLkQzLkl0ZW1DcmFmdGlu" + "Zy5DcmFmdGVyU2F2ZWREYXRhEj0KGWRlcHJlY2F0ZWRfZ29sZF9pZF9ub3Jt" + "YWwYDiABKAsyGi5EMy5PbmxpbmVTZXJ2aWNlLkVudGl0eUlkEj8KG2RlcHJl" + "Y2F0ZWRfZ29sZF9pZF9oYXJkY29yZRgPIAEoCzIaLkQzLk9ubGluZVNlcnZp" + "Y2UuRW50aXR5SWQSJQodZGVwcmVjYXRlZF9zdGFzaF9pY29uc19ub3JtYWwY" + "ECABKAwSKAogZGVwcmVjYXRlZF9hY2NlcHRlZF9saWNlbnNlX2JpdHMYESAB" + "KAQSJwofZGVwcmVjYXRlZF9zdGFzaF9pY29uc19oYXJkY29yZRgSIAEoDBIt" + "Cgxjb25zb2xlX2RhdGEYFSABKAsyFy5EMy5BY2NvdW50LkNvbnNvbGVEYXRh" + "EkYKGmFjY291bnRfd2lkZV90cmFuc21vZ19kYXRhGBcgASgLMiIuRDMuR2Ft" + "ZUJhbGFuY2UuQml0UGFja2VkR2JpZEFycmF5ElAKH2FjY291bnRfd2lkZV9j" + "b3NtZXRpY19pdGVtX2RhdGEYGCABKAsyJy5EMy5Db3NtZXRpY0l0ZW1zLkNv" + "c21ldGljSXRlbVNhdmVkRGF0YRI/ChphY2NvdW50X3dpZGVfY3VycmVuY3lf" + "ZGF0YRgaIAEoCzIbLkQzLkl0ZW1zLkN1cnJlbmN5U2F2ZWREYXRhEjcKEWRl" + "bGl2ZXJlZF9yZXdhcmRzGBsgASgLMhwuRDMuQWNjb3VudC5EZWxpdmVyZWRS" + "ZXdhcmRzEiwKC2NvbnN1bWFibGVzGBwgASgLMhcuRDMuQWNjb3VudC5Db25z" + "dW1hYmxlcyI9Cg1BdmVuZ2VyVmljdGltEhIKCmdiaWRfY2xhc3MYASABKA0S" + "GAoJaXNfZmVtYWxlGAIgASgIOgVmYWxzZSLfAgoHQXZlbmdlchIiChdkZXBy" + "ZWNhdGVkX3BsYXllcl9raWxscxgBIAEoDToBMRIdCgxhdmVuZ2VyX25hbWUY" + "AiACKAk6B0F2ZW5nZXISIgoWZGVwcmVjYXRlZF9tb25zdGVyX3NubxgDIAEo" + "EToCLTESIgoTZGVwcmVjYXRlZF9yZXNvbHZlZBgEIAEoCDoFZmFsc2USOwoR" + "ZGVwcmVjYXRlZF9yZXN1bHQYBSABKA4yGS5EMy5BY2NvdW50LkF2ZW5nZXIu" + "U3RhdGU6BUFMSVZFEhQKCXNlbnRfZnJvbRgGIAIoBDoBMBIXCgxhZmZpeF9i" + "dWNrZXQYByABKAU6ATASKgoHdmljdGltcxgIIAMoCzIZLkQzLkFjY291bnQu" + "QXZlbmdlclZpY3RpbSIxCgVTdGF0ZRIJCgVBTElWRRAAEhEKDUtJTExFRF9Q" + "TEFZRVIQARIKCgZLSUxMRUQQAiKgAQoLQXZlbmdlckRhdGESOAobZGVwcmVj" + "YXRlZF9hdmVuZ2VyX2hhcmRjb3JlGAEgASgLMhMuRDMuQWNjb3VudC5BdmVu" + "Z2VyEikKDGF2ZW5nZXJfc29sbxgCIAEoCzITLkQzLkFjY291bnQuQXZlbmdl" + "chIsCg9hdmVuZ2VyX2ZyaWVuZHMYAyABKAsyEy5EMy5BY2NvdW50LkF2ZW5n" + "ZXIihAEKGkNvbnNvbGVDaGFsbGVuZ2VSaWZ0UmV3YXJkEiIKBWl0ZW1zGAEg" + "AygLMhMuRDMuSXRlbXMuU2F2ZWRJdGVtEhYKDmNoYWxsZW5nZV9yaWZ0GAIg" + "ASgNEhMKC2NyZWF0ZV90aW1lGAMgASgNEhUKDXNlYXNvbl9lYXJuZWQYBCAB" + "KA0iUAogQ29uc29sZUNoYWxsZW5nZVJpZnRQZXJzb25hbEJlc3QSCgoCaWQY" + "ASABKAQSDQoFc2NvcmUYAiABKAQSEQoJdGltZXN0YW1wGAMgASgDIqQFCgtD" + "b25zb2xlRGF0YRIbChB2ZXJzaW9uX3JlcXVpcmVkGAEgASgNOgEwEjcKFGFj" + "aGlldmVtZW50X3NuYXBzaG90GAIgASgLMhkuRDMuQWNoaWV2ZW1lbnRzLlNu" + "YXBzaG90EjMKJ2hpZ2hlc3RfY29tcGxldGVkX2RpZmZpY3VsdHlfZGVwcmVj" + "YXRlZBgDIAEoEToCLTESHAoNaGFzX2RlbW9fc2F2ZRgEIAEoCDoFZmFsc2US" + "LQoMYXZlbmdlcl9kYXRhGAUgASgLMhcuRDMuQWNjb3VudC5BdmVuZ2VyRGF0" + "YRIQCghwcm9ncmVzcxgGIAEoAhIYChBoYXNfYm5ldF9hY2NvdW50GAcgASgI" + "EhsKE2xlZ2FjeV9saWNlbnNlX2JpdHMYCCABKA0SJQodbGVhZGVyYm9hcmRf" + "aGVhbF9hY2hpZXZlbWVudHMYCSABKA0SIgoabGVhZGVyYm9hcmRfaGVhbF9j" + "b25xdWVzdHMYCiADKAQSRQoVY2hhbGxlbmdlX3JpZnRfcmV3YXJkGAsgAygL" + "MiYuRDMuQWNjb3VudC5Db25zb2xlQ2hhbGxlbmdlUmlmdFJld2FyZBIwCihj" + "aGFsbGVuZ2VfcmlmdF9wZXJzb25hbF9iZXN0X3JpZnRfbnVtYmVyGAwgASgN" + "ElIKHGNoYWxsZW5nZV9yaWZ0X3BlcnNvbmFsX2Jlc3QYDSADKAsyLC5EMy5B" + "Y2NvdW50LkNvbnNvbGVDaGFsbGVuZ2VSaWZ0UGVyc29uYWxCZXN0EiMKFmNv" + "bnNvbGVfY3ViZV9iYXNlX3NlZWQYDiABKA06AzY2NhIbChBuZnBfZGVmYXVs" + "dF90aW1lGA8gASgFOgEwEhoKD25mcF9nb2JsaW5fdGltZRgQIAEoBToBMCJE" + "ChpEZWxpdmVyZWRBY2hpZXZlbWVudFJld2FyZBIWCg5hY2hpZXZlbWVudF9p" + "ZBgBIAIoBhIOCgZzZXRfaWQYAiABKAUizQEKEERlbGl2ZXJlZFJld2FyZHMS" + "QgoSYWNoaWV2ZW1lbnRfcmV3YXJkGAEgAygLMiYuRDMuQWNjb3VudC5EZWxp" + "dmVyZWRBY2hpZXZlbWVudFJld2FyZBIkChxlbnRpdGxlZF9yZXdhcmRfbGlj" + "ZW5zZV9iaXRzGAIgASgNEicKH291dHN0YW5kaW5nX3Jld2FyZF9saWNlbnNl" + "X2JpdHMYAyABKA0SJgoebGVnYWN5X2FjaGlldmVtZW50c190b19kZWxpdmVy" + "GAQgAygGIrwBCgpDb25zdW1hYmxlEhsKE2xpY2Vuc2VfaW5zdGFuY2VfaWQY" + "ASABKAQSEgoKbGljZW5zZV9pZBgCIAEoBBIWCg50cmFuc2FjdGlvbl9pZBgD" + "IAEoBBIQCghxdWFudGl0eRgEIAEoAxIUCgxjb25zdW1lX3RpbWUYBSABKAMS" + "EwoLcmV2b2tlX3RpbWUYBiABKAMSDAoEdHlwZRgHIAEoBRIaChJkYXRhX3Bl" + "cnNpc3RfZmxhZ3MYCCABKA0iQAoLQ29uc3VtYWJsZXMSMQoRY29uc3VtZWRf" + "bGljZW5zZXMYASADKAsyFi5EMy5BY2NvdW50LkNvbnN1bWFibGU="), new FileDescriptor[8]
		{
			AttributeSerializerReflection.Descriptor,
			AchievementsReflection.Descriptor,
			ItemsReflection.Descriptor,
			OnlineServiceReflection.Descriptor,
			ItemCraftingReflection.Descriptor,
			CosmeticItemsReflection.Descriptor,
			GameBalanceReflection.Descriptor,
			ChallengeRiftsReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[17]
		{
			new GeneratedClrTypeInfo(typeof(BannerConfiguration), BannerConfiguration.Parser, new string[10] { "BannerShape", "SigilMain", "SigilAccent", "PatternColor", "BackgroundColor", "SigilColor", "SigilPlacement", "Pattern", "UseSigilVariant", "EpicBanner" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Digest), Digest.Parser, new string[14]
			{
				"Version", "LastPlayedHeroId", "BannerConfiguration", "Flags", "PvpCooldown", "SeasonId", "GuildId", "AltLevels", "StashTabsRewardedFromSeasons", "RebirthsUsed",
				"PatchVersion", "ChallengeRiftAccountData", "CompletedSoloRift", "LastPublishTime"
			}, null, new Type[1] { typeof(Digest.Types.Flags) }, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleRandomTransmuteSeed), ConsoleRandomTransmuteSeed.Parser, new string[3] { "ItemSlotKey", "RandomItemSeed", "RandomItemCarry" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleRandomTransmuteSeedList), ConsoleRandomTransmuteSeedList.Parser, new string[1] { "ConsoleRandomTransmuteSeed" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsolePartitionData), ConsolePartitionData.Parser, new string[4] { "SeasonalGiftGbidsRedeemed", "SeasonalRolloverItem", "ConsoleRandomTransmuteSeedList", "SeasonalGiftGbidsRedeemedSet" }, null, null, null, new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(ConsolePartitionData.Types.SeasonalRolloverItem), ConsolePartitionData.Types.SeasonalRolloverItem.Parser, new string[2] { "Item", "CreateTime" }, null, null, null, null)
			}),
			new GeneratedClrTypeInfo(typeof(AccountPartition), AccountPartition.Parser, new string[11]
			{
				"PartitionId", "SavedAttributes", "Items", "CrafterData", "GoldIdDeprecated", "StashIcons", "AcceptedLicenseBits", "AltLevel", "CurrencyData", "Flags",
				"ConsolePartitionData"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedDefinition), SavedDefinition.Parser, new string[27]
			{
				"Version", "Digest", "SavedAttributes", "SeenTutorials", "NumVoteKicksParticipatedIn", "NumVoteKicksInitiated", "NumPublicGamesNoKick", "TimesVoteKicked", "CreateTime", "NumGroupsCreatedDeprecated",
				"Partitions", "DeprecatedSavedAttributesHardcore", "DeprecatedNormalSharedSavedItems", "DeprecatedHardcoreSharedSavedItems", "DeprecatedCrafterNormalData", "DeprecatedCrafterHardcoreData", "DeprecatedGoldIdNormal", "DeprecatedGoldIdHardcore", "DeprecatedStashIconsNormal", "DeprecatedAcceptedLicenseBits",
				"DeprecatedStashIconsHardcore", "ConsoleData", "AccountWideTransmogData", "AccountWideCosmeticItemData", "AccountWideCurrencyData", "DeliveredRewards", "Consumables"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AvengerVictim), AvengerVictim.Parser, new string[2] { "GbidClass", "IsFemale" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Avenger), Avenger.Parser, new string[8] { "DeprecatedPlayerKills", "AvengerName", "DeprecatedMonsterSno", "DeprecatedResolved", "DeprecatedResult", "SentFrom", "AffixBucket", "Victims" }, null, new Type[1] { typeof(Avenger.Types.State) }, null, null),
			new GeneratedClrTypeInfo(typeof(AvengerData), AvengerData.Parser, new string[3] { "DeprecatedAvengerHardcore", "AvengerSolo", "AvengerFriends" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleChallengeRiftReward), ConsoleChallengeRiftReward.Parser, new string[4] { "Items", "ChallengeRift", "CreateTime", "SeasonEarned" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleChallengeRiftPersonalBest), ConsoleChallengeRiftPersonalBest.Parser, new string[3] { "Id", "Score", "Timestamp" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ConsoleData), ConsoleData.Parser, new string[16]
			{
				"VersionRequired", "AchievementSnapshot", "HighestCompletedDifficultyDeprecated", "HasDemoSave", "AvengerData", "Progress", "HasBnetAccount", "LegacyLicenseBits", "LeaderboardHealAchievements", "LeaderboardHealConquests",
				"ChallengeRiftReward", "ChallengeRiftPersonalBestRiftNumber", "ChallengeRiftPersonalBest", "ConsoleCubeBaseSeed", "NfpDefaultTime", "NfpGoblinTime"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DeliveredAchievementReward), DeliveredAchievementReward.Parser, new string[2] { "AchievementId", "SetId" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DeliveredRewards), DeliveredRewards.Parser, new string[4] { "AchievementReward", "EntitledRewardLicenseBits", "OutstandingRewardLicenseBits", "LegacyAchievementsToDeliver" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Consumable), Consumable.Parser, new string[8] { "LicenseInstanceId", "LicenseId", "TransactionId", "Quantity", "ConsumeTime", "RevokeTime", "Type", "DataPersistFlags" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Consumables), Consumables.Parser, new string[1] { "ConsumedLicenses" }, null, null, null, null)
		}));
	}
}
