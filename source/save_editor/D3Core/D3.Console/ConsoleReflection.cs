using System;
using D3.Account;
using D3.Hero;
using D3.OnlineService;
using D3.Profile;
using Google.Protobuf.Reflection;

namespace D3.Console;

public static class ConsoleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConsoleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1Db25zb2xlLnByb3RvEgpEMy5Db25zb2xlGgpIZXJvLnByb3RvGhBIZXJv" + "Q29tbW9uLnByb3RvGhNPbmxpbmVTZXJ2aWNlLnByb3RvGg1Qcm9maWxlLnBy" + "b3RvGg1BY2NvdW50LnByb3RvItMECghIZXJvSW5mbxIrCgdoZXJvX2lkGAEg" + "AigLMhouRDMuT25saW5lU2VydmljZS5FbnRpdHlJZBIRCgloZXJvX25hbWUY" + "AiACKAkSEgoKZ2JpZF9jbGFzcxgDIAIoDxINCgVsZXZlbBgEIAIoERIRCglh" + "bHRfbGV2ZWwYBSACKBESFAoMcGxheWVyX2ZsYWdzGAYgAigNEhcKD2xhc3Rf" + "cGxheWVkX2FjdBgHIAIoERIpCiFsYXN0X3BsYXllZF9kaWZmaWN1bHR5X2Rl" + "cHJlY2F0ZWQYCCABKBESMgoQdmlzdWFsX2VxdWlwbWVudBgJIAIoCzIYLkQz" + "Lkhlcm8uVmlzdWFsRXF1aXBtZW50EhYKC2NyZWF0ZV90aW1lGAogAigNOgEw" + "EhAKCGZpbGVuYW1lGAsgAigJEhIKCmRlYXRoX3RpbWUYDCACKA0SKwoLa2ls" + "bGVyX2luZm8YDSACKAsyFi5EMy5Qcm9maWxlLktpbGxlckluZm8SEwoLa2ls" + "bGVyX25hbWUYEyABKAkSFwoPbW9uc3RlcnNfa2lsbGVkGA4gAigEEhUKDWVs" + "aXRlc19raWxsZWQYECACKAQSFgoOZ29sZF9jb2xsZWN0ZWQYDyACKAQSEwoL" + "dGltZV9wbGF5ZWQYESABKA0SMQomaGlnaGVzdF91bmxvY2tlZF9kaWZmaWN1" + "bHR5X2RlcHJlY2F0ZWQYEiABKBE6ATASGQoOc2Vhc29uX2NyZWF0ZWQYFCAB" + "KA06ATASGAoNcGxheWVyX2ZsYWdzMhgVIAEoDToBMCI0CgxIZXJvSW5mb0xp" + "c3QSJAoGaGVyb2VzGAEgAygLMhQuRDMuQ29uc29sZS5IZXJvSW5mbyJrCgdQ" + "cm9maWxlEjMKD2FjY291bnRfcHJvZmlsZRgBIAIoCzIaLkQzLlByb2ZpbGUu" + "QWNjb3VudFByb2ZpbGUSKwoNZmFsbGVuX2hlcm9lcxgCIAMoCzIULkQzLkNv" + "bnNvbGUuSGVyb0luZm8ibgoTQmFsYW5jZVVwZGF0ZUNvbmZpZxIVCg10aXRs" + "ZV92ZXJzaW9uGAEgASgREg8KB3ZlcnNpb24YAiABKBESCwoDdG9jGAMgASgJ" + "Eg4KBmxvY2FsZRgEIAEoCRISCgpsb2NhbGVfdG9jGAUgASgJIqsCCg1NaWdy" + "YXRpb25EYXRhEhUKDXRpdGxlX3ZlcnNpb24YASACKA0SFwoPZXhwb3J0X3Bs" + "YXRmb3JtGAIgAigNEiwKB2FjY291bnQYAyACKAsyGy5EMy5BY2NvdW50LlNh" + "dmVkRGVmaW5pdGlvbhIkCgdwcm9maWxlGAQgAigLMhMuRDMuQ29uc29sZS5Q" + "cm9maWxlEigKBmhlcm9lcxgFIAMoCzIYLkQzLkhlcm8uU2F2ZWREZWZpbml0" + "aW9uEhAKCGxpY2Vuc2VzGAYgASgNIloKCFBsYXRmb3JtEhQKEFBMQVRGT1JN" + "X1hCT1gzNjAQARIUChBQTEFURk9STV9YQk9YT05FEAISEAoMUExBVEZPUk1f" + "UFMzEAMSEAoMUExBVEZPUk1fUFM0EAQ="), new FileDescriptor[5]
		{
			HeroReflection.Descriptor,
			HeroCommonReflection.Descriptor,
			OnlineServiceReflection.Descriptor,
			ProfileReflection.Descriptor,
			AccountReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(HeroInfo), HeroInfo.Parser, new string[21]
			{
				"HeroId", "HeroName", "GbidClass", "Level", "AltLevel", "PlayerFlags", "LastPlayedAct", "LastPlayedDifficultyDeprecated", "VisualEquipment", "CreateTime",
				"Filename", "DeathTime", "KillerInfo", "KillerName", "MonstersKilled", "ElitesKilled", "GoldCollected", "TimePlayed", "HighestUnlockedDifficultyDeprecated", "SeasonCreated",
				"PlayerFlags2"
			}, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroInfoList), HeroInfoList.Parser, new string[1] { "Heroes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Profile), Profile.Parser, new string[2] { "AccountProfile", "FallenHeroes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BalanceUpdateConfig), BalanceUpdateConfig.Parser, new string[5] { "TitleVersion", "Version", "Toc", "Locale", "LocaleToc" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MigrationData), MigrationData.Parser, new string[6] { "TitleVersion", "ExportPlatform", "Account", "Profile", "Heroes", "Licenses" }, null, new Type[1] { typeof(MigrationData.Types.Platform) }, null, null)
		}));
	}
}
