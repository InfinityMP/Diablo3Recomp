using System;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

public static class OnlineServiceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static OnlineServiceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNPbmxpbmVTZXJ2aWNlLnByb3RvEhBEMy5PbmxpbmVTZXJ2aWNlIjEKCEVu" + "dGl0eUlkEhIKB2lkX2hpZ2gYASACKAQ6ATASEQoGaWRfbG93GAIgAigEOgEw" + "Iv0BCgZHYW1lSWQSHgoPbWF0Y2htYWtlcl9ob3N0GAEgASgEOgEwQgIYARIf" + "ChBtYXRjaG1ha2VyX3Byb3h5GAIgASgEOgEwQgIYARIcCg1tYXRjaG1ha2Vy" + "X2lkGAUgASgNOgEwQgIYARIeCg9nYW1lc2VydmVyX2hvc3QYAyABKAQ6ATBC" + "AhgBEh8KEGdhbWVzZXJ2ZXJfcHJveHkYBCABKAQ6ATBCAhgBEhsKEGdhbWVf" + "aW5zdGFuY2VfaWQYBiABKA06ATASGgoPbWF0Y2htYWtlcl9ndWlkGAcgASgE" + "OgEwEhoKD2dhbWVzZXJ2ZXJfZ3VpZBgIIAEoBDoBMCIvCgZJdGVtSWQSEgoH" + "aWRfaGlnaBgBIAIoBDoBMBIRCgZpZF9sb3cYAiACKAQ6ATAiSQoRR2FtZUFj" + "Y291bnRIYW5kbGUSDQoCaWQYASACKAc6ATASEgoHcHJvZ3JhbRgCIAIoBzoB" + "MBIRCgZyZWdpb24YAyACKA06ATAiHAoGSGVyb0lkEhIKB2hlcm9faWQYASAC" + "KAQ6ATAiewoJQ2hhbm5lbElkEgwKBHR5cGUYASABKA0SLgoEaG9zdBgCIAEo" + "CzIgLkQzLk9ubGluZVNlcnZpY2UuQ2hhbm5lbElkLkhvc3QSCgoCaWQYAyAB" + "KAcaJAoESG9zdBINCgVsYWJlbBgBIAIoDRINCgVlcG9jaBgCIAIoDSLvAgoj" + "Q2FtcGFpZ25PckFkdmVudHVyZU1vZGVDcmVhdGVQYXJhbXMSDgoDYWN0GAEg" + "AigROgEwEhUKCXNub19xdWVzdBgCIAIoDzoCLTESGQoNcXVlc3Rfc3RlcF9p" + "ZBgDIAIoBToCLTESPAoYcmVzdW1lX2Zyb21fc2F2ZV9oZXJvX2lkGAQgASgL" + "MhouRDMuT25saW5lU2VydmljZS5FbnRpdHlJZBIpChpkZXByZWNhdGVkX29w" + "ZW5fdG9fZnJpZW5kcxgFIAEoCDoFZmFsc2USKgoiZGVwcmVjYXRlZF9vcGVu" + "X3RvX2ZyaWVuZHNfbWVzc2FnZRgGIAEoCRIWCg5oYW5kaWNhcF9sZXZlbBgH" + "IAEoBRIQCghnYW1lX3RhZxgIIAEoCRIZCg1tb25zdGVyX2xldmVsGAkgASgF" + "OgItMRIsCiRkZXByZWNhdGVkX3dlZWtseV9jaGFsbGVuZ2Vfb3ZlcnJpZGUY" + "CiABKAUiKAoPUHZQQ3JlYXRlUGFyYW1zEhUKCXNub193b3JsZBgBIAIoDzoC" + "LTEiMwoVQ2hhbGxlbmdlQ3JlYXRlUGFyYW1zEhoKEmNoYWxsZW5nZV9vdmVy" + "cmlkZRgBIAEoDSKuAgoQR2FtZUNyZWF0ZVBhcmFtcxIRCglnYW1lX3R5cGUY" + "ASACKBESGQoOY3JlYXRpb25fZmxhZ3MYAiACKA06ATASWQoaY2FtcGFpZ25f" + "b3JfYWR2ZW50dXJlX21vZGUYAyABKAsyNS5EMy5PbmxpbmVTZXJ2aWNlLkNh" + "bXBhaWduT3JBZHZlbnR1cmVNb2RlQ3JlYXRlUGFyYW1zEi4KA3B2cBgEIAEo" + "CzIhLkQzLk9ubGluZVNlcnZpY2UuUHZQQ3JlYXRlUGFyYW1zEgwKBG5hbWUY" + "BSABKAkSFwoPb3Blbl90b19mcmllbmRzGAYgASgIEjoKCWNoYWxsZW5nZRgH" + "IAEoCzInLkQzLk9ubGluZVNlcnZpY2UuQ2hhbGxlbmdlQ3JlYXRlUGFyYW1z" + "IqABChBIZXJvQ3JlYXRlUGFyYW1zEgwKBG5hbWUYASACKAkSFgoKZ2JpZF9j" + "bGFzcxgCIAIoDzoCLTESGgoLaXNfaGFyZGNvcmUYAyACKAg6BWZhbHNlEhgK" + "CWlzX2ZlbWFsZRgEIAIoCDoFZmFsc2USGAoJaXNfc2Vhc29uGAUgAigIOgVm" + "YWxzZRIWCgdpc19zb2xvGAYgASgIOgVmYWxzZSJPCg1Db250ZW50SGFuZGxl" + "EgwKBGhhc2gYASABKAkSDQoFdXNhZ2UYAiABKAkSDgoGcmVnaW9uGAMgASgJ" + "EhEKCXByb3RvX3VybBgEIAEoCSJbCg5Db250ZW50TGljZW5zZRIKCgJpZBgB" + "IAIoBRITCgtleHBpcmVfdGltZRgCIAEoBBIQCghxdWFudGl0eRgDIAEoDRIW" + "Cg5wcm9wZXJ0eV9mbGFncxgEIAEoDSJFCg9Db250ZW50TGljZW5zZXMSMgoI" + "bGljZW5zZXMYASADKAsyIC5EMy5PbmxpbmVTZXJ2aWNlLkNvbnRlbnRMaWNl" + "bnNl"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[14]
		{
			new GeneratedClrTypeInfo(typeof(EntityId), EntityId.Parser, new string[2] { "IdHigh", "IdLow" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GameId), GameId.Parser, new string[8] { "MatchmakerHost", "MatchmakerProxy", "MatchmakerId", "GameserverHost", "GameserverProxy", "GameInstanceId", "MatchmakerGuid", "GameserverGuid" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ItemId), ItemId.Parser, new string[2] { "IdHigh", "IdLow" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GameAccountHandle), GameAccountHandle.Parser, new string[3] { "Id", "Program", "Region" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroId), HeroId.Parser, new string[1] { "HeroId_" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChannelId), ChannelId.Parser, new string[3] { "Type", "Host", "Id" }, null, null, null, new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(ChannelId.Types.Host), ChannelId.Types.Host.Parser, new string[2] { "Label", "Epoch" }, null, null, null, null)
			}),
			new GeneratedClrTypeInfo(typeof(CampaignOrAdventureModeCreateParams), CampaignOrAdventureModeCreateParams.Parser, new string[10] { "Act", "SnoQuest", "QuestStepId", "ResumeFromSaveHeroId", "DeprecatedOpenToFriends", "DeprecatedOpenToFriendsMessage", "HandicapLevel", "GameTag", "MonsterLevel", "DeprecatedWeeklyChallengeOverride" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PvPCreateParams), PvPCreateParams.Parser, new string[1] { "SnoWorld" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ChallengeCreateParams), ChallengeCreateParams.Parser, new string[1] { "ChallengeOverride" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(GameCreateParams), GameCreateParams.Parser, new string[7] { "GameType", "CreationFlags", "CampaignOrAdventureMode", "Pvp", "Name", "OpenToFriends", "Challenge" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(HeroCreateParams), HeroCreateParams.Parser, new string[6] { "Name", "GbidClass", "IsHardcore", "IsFemale", "IsSeason", "IsSolo" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ContentHandle), ContentHandle.Parser, new string[4] { "Hash", "Usage", "Region", "ProtoUrl" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ContentLicense), ContentLicense.Parser, new string[4] { "Id", "ExpireTime", "Quantity", "PropertyFlags" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(ContentLicenses), ContentLicenses.Parser, new string[1] { "Licenses" }, null, null, null, null)
		}));
	}
}
