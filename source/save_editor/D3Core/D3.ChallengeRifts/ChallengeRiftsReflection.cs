using System;
using D3.Hero;
using Google.Protobuf.Reflection;

namespace D3.ChallengeRifts;

public static class ChallengeRiftsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ChallengeRiftsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChRDaGFsbGVuZ2VSaWZ0cy5wcm90bxIRRDMuQ2hhbGxlbmdlUmlmdHMaEEhl" + "cm9Db21tb24ucHJvdG8i5wEKDUNoYWxsZW5nZURhdGESGAoQY2hhbGxlbmdl" + "X251bWJlchgBIAEoDRIhChljaGFsbGVuZ2Vfc3RhcnRfdW5peF90aW1lGAIg" + "ASgDEioKImNoYWxsZW5nZV9sYXN0X2Jyb2FkY2FzdF91bml4X3RpbWUYAyAB" + "KAMSJwofY2hhbGxlbmdlX2VuZF91bml4X3RpbWVfY29uc29sZRgEIAEoAxIW" + "Cg5jaGFsbGVuZ2VfaGFzaBgFIAEoBBIsCiFjaGFsbGVuZ2VfbmVwaGFsZW1f" + "b3JiX211bHRpcGxpZXIYBiABKAI6ATEiiwEKC0FjY291bnREYXRhEiQKHGxh" + "c3RfY2hhbGxlbmdlX3Jld2FyZF9lYXJuZWQYASABKA0SHAoUbGFzdF9jaGFs" + "bGVuZ2VfdHJpZWQYAiABKA0SOAoTc2F2ZWRfY29udmVyc2F0aW9ucxgDIAEo" + "CzIbLkQzLkhlcm8uU2F2ZWRDb252ZXJzYXRpb25z"), new FileDescriptor[1] { HeroCommonReflection.Descriptor }, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(ChallengeData), ChallengeData.Parser, new string[6] { "ChallengeNumber", "ChallengeStartUnixTime", "ChallengeLastBroadcastUnixTime", "ChallengeEndUnixTimeConsole", "ChallengeHash", "ChallengeNephalemOrbMultiplier" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AccountData), AccountData.Parser, new string[3] { "LastChallengeRewardEarned", "LastChallengeTried", "SavedConversations" }, null, null, null, null)
		}));
	}
}
