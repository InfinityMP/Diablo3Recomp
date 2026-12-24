using System;
using D3.Hero;
using D3.Items;
using D3.OnlineService;
using Google.Protobuf.Reflection;

namespace D3.Profile;

public static class ProfileReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ProfileReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1Qcm9maWxlLnByb3RvEgpEMy5Qcm9maWxlGgtJdGVtcy5wcm90bxoTT25s" + "aW5lU2VydmljZS5wcm90bxoQSGVyb0NvbW1vbi5wcm90byJ6CglDbGFzc0lu" + "Zm8SEwoIcGxheXRpbWUYASABKAQ6ATASGAoNaGlnaGVzdF9sZXZlbBgCIAEo" + "DToBMBIoCh1kZXByZWNhdGVkX2hpZ2hlc3RfZGlmZmljdWx0eRgDIAEoDToB" + "MBIUCglwdnBfZ2FtZXMYBCABKA06ATAiOQoNU2tpbGxXaXRoUnVuZRIRCgVz" + "a2lsbBgBIAIoDzoCLTESFQoJcnVuZV90eXBlGAIgASgROgItMSI7Cg9Ta2ls" + "bHNXaXRoUnVuZXMSKAoFcnVuZXMYASADKAsyGS5EMy5Qcm9maWxlLlNraWxs" + "V2l0aFJ1bmUiIwoNUGFzc2l2ZVNraWxscxISCgpzbm9fdHJhaXRzGAEgAygP" + "IjYKFlBhcmFnb25Qb2ludEFsbG9jYXRpb24SDAoEc2xvdBgBIAEoBxIOCgZw" + "b2ludHMYAiABKA0iTwoXUGFyYWdvblBvaW50QWxsb2NhdGlvbnMSNAoIY2F0" + "ZWdvcnkYASADKAsyIi5EMy5Qcm9maWxlLlBhcmFnb25Qb2ludEFsbG9jYXRp" + "b24iMAoPTGVnZW5kYXJ5UG93ZXJzEh0KFWdiaWRfbGVnZW5kYXJ5X3Bvd2Vy" + "cxgBIAMoDyJNCgpLaWxsZXJJbmZvEhYKCnNub19raWxsZXIYASABKAU6Ai0x" + "Eg4KBnJhcml0eRgCIAEoDRIXCg9yYXJlX25hbWVfZ2JpZHMYAyADKAUihwgK" + "C0hlcm9Qcm9maWxlEhcKD21vbnN0ZXJzX2tpbGxlZBgBIAEoBBIVCg1lbGl0" + "ZXNfa2lsbGVkGAIgASgEEhYKDmdvbGRfY29sbGVjdGVkGAMgASgEEhUKDWhp" + "Z2hlc3RfbGV2ZWwYBCABKA0SJQodZGVwcmVjYXRlZF9oaWdoZXN0X2RpZmZp" + "Y3VsdHkYBSABKA0SEwoLY3JlYXRlX3RpbWUYBiABKA0SFwoIaGFyZGNvcmUY" + "ByABKAg6BWZhbHNlEhAKCHN0cmVuZ3RoGAggASgNEhEKCWRleHRlcml0eRgJ" + "IAEoDRIUCgxpbnRlbGxpZ2VuY2UYCiABKA0SEAoIdml0YWxpdHkYCyABKA0S" + "GAoQZGVwcmVjYXRlZF9hcm1vchgMIAEoDRILCgNkcHMYDSABKAISFQoNcmVz" + "aXN0X2FyY2FuZRgOIAEoDRITCgtyZXNpc3RfZmlyZRgPIAEoDRIYChByZXNp" + "c3RfbGlnaHRuaW5nGBAgASgNEhUKDXJlc2lzdF9wb2lzb24YESABKA0SEwoL" + "cmVzaXN0X2NvbGQYEiABKA0SJQoJZXF1aXBtZW50GBMgASgLMhIuRDMuSXRl" + "bXMuSXRlbUxpc3QSNgoRc25vX2FjdGl2ZV9za2lsbHMYFCABKAsyGy5EMy5Q" + "cm9maWxlLlNraWxsc1dpdGhSdW5lcxItCgpzbm9fdHJhaXRzGBUgASgLMhku" + "RDMuUHJvZmlsZS5QYXNzaXZlU2tpbGxzEhIKCmRlYXRoX3RpbWUYFiABKA0S" + "KwoLa2lsbGVyX2luZm8YFyABKAsyFi5EMy5Qcm9maWxlLktpbGxlckluZm8S" + "GQoRc25vX2tpbGxfbG9jYXRpb24YGCABKA0SKwoHaGVyb19pZBgbIAEoCzIa" + "LkQzLk9ubGluZVNlcnZpY2UuRW50aXR5SWQSIgoaZGVwcmVjYXRlZF9kYW1h" + "Z2VfaW5jcmVhc2UYHCABKAISHgoWZGVwcmVjYXRlZF9jcml0X2NoYW5jZRgd" + "IAEoAhIjChtkZXByZWNhdGVkX2RhbWFnZV9yZWR1Y3Rpb24YHiABKAISFwoP" + "ZGVwcmVjYXRlZF9saWZlGB8gASgNEhEKCXB2cF9nbG9yeRgjIAEoDRIQCghw" + "dnBfd2lucxgkIAEoDRIVCg1wdnBfdGFrZWRvd25zGCUgASgNEhIKCnB2cF9k" + "YW1hZ2UYJiABKAQSEQoJdG91Z2huZXNzGCcgASgCEg8KB2hlYWxpbmcYKCAB" + "KAISNQoQbGVnZW5kYXJ5X3Bvd2VycxgpIAEoCzIbLkQzLlByb2ZpbGUuTGVn" + "ZW5kYXJ5UG93ZXJzEhoKEmFsdF9sZXZlbF9hdF9kZWF0aBgqIAEoBSI5Cg9I" + "ZXJvUHJvZmlsZUxpc3QSJgoFaGVyb3MYASADKAsyFy5EMy5Qcm9maWxlLkhl" + "cm9Qcm9maWxlIsQBCg9IZXJvTWluaVByb2ZpbGUSDwoHaGVyb19pZBgBIAIo" + "DRIRCgloZXJvX25hbWUYAiACKAkSFwoPaGVyb19nYmlkX2NsYXNzGAMgAigP" + "EhIKCmhlcm9fZmxhZ3MYBCACKA0SEgoKaGVyb19sZXZlbBgFIAIoDRI3ChVo" + "ZXJvX3Zpc3VhbF9lcXVpcG1lbnQYBiACKAsyGC5EMy5IZXJvLlZpc3VhbEVx" + "dWlwbWVudBITCgtoZXJvX2ZsYWdzMhgHIAEoDSL1CQoOQWNjb3VudFByb2Zp" + "bGUSJQodZGVwcmVjYXRlZF9oaWdoZXN0X2RpZmZpY3VsdHkYASABKA0SIQoZ" + "aGlnaGVzdF9ib3NzX2RpZmZpY3VsdHlfMRgCIAEoDRIhChloaWdoZXN0X2Jv" + "c3NfZGlmZmljdWx0eV8yGAMgASgNEiEKGWhpZ2hlc3RfYm9zc19kaWZmaWN1" + "bHR5XzMYBCABKA0SIQoZaGlnaGVzdF9ib3NzX2RpZmZpY3VsdHlfNBgFIAEo" + "DRIaCg9tb25zdGVyc19raWxsZWQYBiABKAQ6ATASGAoNZWxpdGVzX2tpbGxl" + "ZBgHIAEoBDoBMBIZCg5nb2xkX2NvbGxlY3RlZBgIIAEoBDoBMBIeChZoaWdo" + "ZXN0X2hhcmRjb3JlX2xldmVsGAkgASgEEiAKGGhhcmRjb3JlX21vbnN0ZXJz" + "X2tpbGxlZBgKIAEoBBIuCg9jbGFzc19iYXJiYXJpYW4YCyABKAsyFS5EMy5Q" + "cm9maWxlLkNsYXNzSW5mbxIwChFjbGFzc19kZW1vbmh1bnRlchgMIAEoCzIV" + "LkQzLlByb2ZpbGUuQ2xhc3NJbmZvEikKCmNsYXNzX21vbmsYDSABKAsyFS5E" + "My5Qcm9maWxlLkNsYXNzSW5mbxIwChFjbGFzc193aXRjaGRvY3RvchgOIAEo" + "CzIVLkQzLlByb2ZpbGUuQ2xhc3NJbmZvEisKDGNsYXNzX3dpemFyZBgPIAEo" + "CzIVLkQzLlByb2ZpbGUuQ2xhc3NJbmZvEi0KDmNsYXNzX2NydXNhZGVyGBAg" + "ASgLMhUuRDMuUHJvZmlsZS5DbGFzc0luZm8SMAoRY2xhc3NfbmVjcm9tYW5j" + "ZXIYESABKAsyFS5EMy5Qcm9maWxlLkNsYXNzSW5mbxIQCghwdnBfd2lucxgS" + "IAEoDRIVCg1wdnBfdGFrZWRvd25zGBMgASgNEhIKCnB2cF9kYW1hZ2UYFCAB" + "KAQSFAoJc2Vhc29uX2lkGBUgASgNOgEwEiEKGWhpZ2hlc3RfYm9zc19kaWZm" + "aWN1bHR5XzUYFiABKA0SLAokZGVwcmVjYXRlZF9iZXN0X2xhZGRlcl9wYXJh" + "Z29uX2xldmVsGBcgASgNEhgKDXBhcmFnb25fbGV2ZWwYGCABKA06ATASGgoP" + "cGFyYWdvbl94cF9uZXh0GBkgASgEOgEwEg8KB3NlYXNvbnMYGiADKA0SIQoW" + "cGFyYWdvbl9sZXZlbF9oYXJkY29yZRgbIAEoDToBMBIjChhwYXJhZ29uX3hw" + "X25leHRfaGFyZGNvcmUYHCABKAQ6ATASHQoSYm91bnRpZXNfY29tcGxldGVk" + "GB0gASgNOgEwEh4KE2xvb3RfcnVuc19jb21wbGV0ZWQYHiABKA06ATASGAoN" + "aGlnaGVzdF9sZXZlbBgfIAEoBDoBMBIhChZibG9vZF9zaGFyZHNfY29sbGVj" + "dGVkGCAgASgEOgEwEisKBmhlcm9lcxgiIAMoCzIbLkQzLlByb2ZpbGUuSGVy" + "b01pbmlQcm9maWxlEiQKHGxlYWRlcmJvYXJkX2VyYXNfd2l0aF9zY29yZXMY" + "IyADKA0SGQoRbnVtX2ZhbGxlbl9oZXJvZXMYJCABKA0SGwoTc2Vhc29uX2pv" + "dXJuZXlfcmFuaxglIAEoBBIWCg5kZWxldGVkX2hlcm9lcxgmIAMoDSJSCg5Q" + "dnBNYXRjaFBsYXllchISCgphY2NvdW50X2lkGAEgASgEEhIKCmdiaWRfY2xh" + "c3MYAiABKA0SGAoJaXNfZmVtYWxlGAMgASgIOgVmYWxzZSJpCg9QdnBNYXRj" + "aFBsYXllcnMSKgoGdGVhbV8wGAEgAygLMhouRDMuUHJvZmlsZS5QdnBNYXRj" + "aFBsYXllchIqCgZ0ZWFtXzEYAiADKAsyGi5EMy5Qcm9maWxlLlB2cE1hdGNo" + "UGxheWVyIqoBCghQdnBNYXRjaBINCgVhcmVuYRgBIAEoDRIsCgdwbGF5ZXJz" + "GAIgASgLMhsuRDMuUHJvZmlsZS5QdnBNYXRjaFBsYXllcnMSFAoMc2NvcmVf" + "dGVhbV8wGAMgASgNEhQKDHNjb3JlX3RlYW1fMRgEIAEoDRIRCglwbGF5X3Rp" + "bWUYBSABKA0SDwoHaGVyb19pZBgGIAEoDRIRCglnYW1lX21vZGUYByABKA0i" + "NQoMUHZwTWF0Y2hMaXN0EiUKB21hdGNoZXMYASADKAsyFC5EMy5Qcm9maWxl" + "LlB2cE1hdGNoIqkBCgdQdnBUZWFtEg8KB3RlYW1faWQYASABKAQSDgoGcmF0" + "aW5nGAIgASgCEhcKD3JhdGluZ192YXJpYW5jZRgDIAEoAhIRCglib290c3Ry" + "YXAYBCABKAISFAoMZ2FtZXNfcGxheWVkGAUgASgFEhMKC2xhc3RfcGxheWVk" + "GAYgASgNEhMKC251bV9tZW1iZXJzGAcgASgFEhEKCWdhbWVfbW9kZRgIIAEo" + "BQ=="), new FileDescriptor[3]
		{
			ItemsReflection.Descriptor,
			OnlineServiceReflection.Descriptor,
			HeroCommonReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[17]
		{
			new GeneratedClrTypeInfo(typeof(ClassInfo), ClassInfo.Parser, new string[4] { "Playtime", "HighestLevel", "DeprecatedHighestDifficulty", "PvpGames" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SkillWithRune), SkillWithRune.Parser, new string[2] { "Skill", "RuneType" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SkillsWithRunes), SkillsWithRunes.Parser, new string[1] { "Runes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PassiveSkills), PassiveSkills.Parser, new string[1] { "SnoTraits" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ParagonPointAllocation), ParagonPointAllocation.Parser, new string[2] { "Slot", "Points" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ParagonPointAllocations), ParagonPointAllocations.Parser, new string[1] { "Category" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(LegendaryPowers), LegendaryPowers.Parser, new string[1] { "GbidLegendaryPowers" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(KillerInfo), KillerInfo.Parser, new string[3] { "SnoKiller", "Rarity", "RareNameGbids" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroProfile), HeroProfile.Parser, new string[37]
			{
				"MonstersKilled", "ElitesKilled", "GoldCollected", "HighestLevel", "DeprecatedHighestDifficulty", "CreateTime", "Hardcore", "Strength", "Dexterity", "Intelligence",
				"Vitality", "DeprecatedArmor", "Dps", "ResistArcane", "ResistFire", "ResistLightning", "ResistPoison", "ResistCold", "Equipment", "SnoActiveSkills",
				"SnoTraits", "DeathTime", "KillerInfo", "SnoKillLocation", "HeroId", "DeprecatedDamageIncrease", "DeprecatedCritChance", "DeprecatedDamageReduction", "DeprecatedLife", "PvpGlory",
				"PvpWins", "PvpTakedowns", "PvpDamage", "Toughness", "Healing", "LegendaryPowers", "AltLevelAtDeath"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroProfileList), HeroProfileList.Parser, new string[1] { "Heros" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroMiniProfile), HeroMiniProfile.Parser, new string[7] { "HeroId", "HeroName", "HeroGbidClass", "HeroFlags", "HeroLevel", "HeroVisualEquipment", "HeroFlags2" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AccountProfile), AccountProfile.Parser, new string[37]
			{
				"DeprecatedHighestDifficulty", "HighestBossDifficulty1", "HighestBossDifficulty2", "HighestBossDifficulty3", "HighestBossDifficulty4", "MonstersKilled", "ElitesKilled", "GoldCollected", "HighestHardcoreLevel", "HardcoreMonstersKilled",
				"ClassBarbarian", "ClassDemonhunter", "ClassMonk", "ClassWitchdoctor", "ClassWizard", "ClassCrusader", "ClassNecromancer", "PvpWins", "PvpTakedowns", "PvpDamage",
				"SeasonId", "HighestBossDifficulty5", "DeprecatedBestLadderParagonLevel", "ParagonLevel", "ParagonXpNext", "Seasons", "ParagonLevelHardcore", "ParagonXpNextHardcore", "BountiesCompleted", "LootRunsCompleted",
				"HighestLevel", "BloodShardsCollected", "Heroes", "LeaderboardErasWithScores", "NumFallenHeroes", "SeasonJourneyRank", "DeletedHeroes"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvpMatchPlayer), PvpMatchPlayer.Parser, new string[3] { "AccountId", "GbidClass", "IsFemale" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvpMatchPlayers), PvpMatchPlayers.Parser, new string[2] { "Team0", "Team1" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvpMatch), PvpMatch.Parser, new string[7] { "Arena", "Players", "ScoreTeam0", "ScoreTeam1", "PlayTime", "HeroId", "GameMode" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvpMatchList), PvpMatchList.Parser, new string[1] { "Matches" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvpTeam), PvpTeam.Parser, new string[8] { "TeamId", "Rating", "RatingVariance", "Bootstrap", "GamesPlayed", "LastPlayed", "NumMembers", "GameMode" }, null, null, null, null)
		}));
	}
}
