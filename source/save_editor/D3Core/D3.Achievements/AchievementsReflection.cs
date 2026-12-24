using System;
using D3.OnlineService;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

public static class AchievementsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AchievementsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJBY2hpZXZlbWVudHMucHJvdG8SD0QzLkFjaGlldmVtZW50cxoTT25saW5l" + "U2VydmljZS5wcm90byJeChdBY2hpZXZlbWVudFVwZGF0ZVJlY29yZBIWCg5h" + "Y2hpZXZlbWVudF9pZBgBIAIoBBISCgpjb21wbGV0aW9uGAIgAigFEhcKD2Fj" + "aGlldmVtZW50X3NldBgDIAEoDSKFAQoUQ3JpdGVyaWFVcGRhdGVSZWNvcmQS" + "IgoaY3JpdGVyaWFfSWRfMzJfYW5kX2ZsYWdzXzgYASACKA0SGAoNc3RhcnRf" + "dGltZV8zMhgCIAEoDToBMBIWCgtxdWFudGl0eV8zMhgDIAEoDToBMBIXCg9h" + "Y2hpZXZlbWVudF9zZXQYBCABKA0ivwEKCFNuYXBzaG90EkYKFGFjaGlldmVt" + "ZW50X3NuYXBzaG90GAEgAygLMiguRDMuQWNoaWV2ZW1lbnRzLkFjaGlldmVt" + "ZW50VXBkYXRlUmVjb3JkEkAKEWNyaXRlcmlhX3NuYXBzaG90GAIgAygLMiUu" + "RDMuQWNoaWV2ZW1lbnRzLkNyaXRlcmlhVXBkYXRlUmVjb3JkEhEKBmhlYWRl" + "chgDIAEoBDoBMBIWCg5jb250ZW50X2hhbmRsZRgEIAEoCSJXChFQYXJ0aXRp" + "b25TbmFwc2hvdBIRCglwYXJ0aXRpb24YASABKA0SLwoMYWNoaWV2ZW1lbnRz" + "GAIgASgLMhkuRDMuQWNoaWV2ZW1lbnRzLlNuYXBzaG90IiUKFUFjaGlldmVt" + "ZW50c1Jlc2V0RGF0ZRIMCgRkYXRlGAEgASgDIncKHkFjaGlldmVtZW50QXdh" + "cmRlZE5vdGlmaWNhdGlvbhI8Cg9nYW1lX2FjY291bnRfaWQYASACKAsyIy5E" + "My5PbmxpbmVTZXJ2aWNlLkdhbWVBY2NvdW50SGFuZGxlEhcKD2FjaGlldmVt" + "ZW50X2lkcxgCIAMoBCI4Cg1EQkFjaGlldmVtZW50EhMKC2FjaGlldmVtZW50" + "GAEgAigNEhIKCmNvbXBsZXRpb24YAiACKA0iRgoOREJBY2hpZXZlbWVudHMS" + "NAoMYWNoaWV2ZW1lbnRzGAEgAygLMh4uRDMuQWNoaWV2ZW1lbnRzLkRCQWNo" + "aWV2ZW1lbnQ="), new FileDescriptor[1] { OnlineServiceReflection.Descriptor }, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(AchievementUpdateRecord), AchievementUpdateRecord.Parser, new string[3] { "AchievementId", "Completion", "AchievementSet" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CriteriaUpdateRecord), CriteriaUpdateRecord.Parser, new string[4] { "CriteriaId32AndFlags8", "StartTime32", "Quantity32", "AchievementSet" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(Snapshot), Snapshot.Parser, new string[4] { "AchievementSnapshot", "CriteriaSnapshot", "Header", "ContentHandle" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(PartitionSnapshot), PartitionSnapshot.Parser, new string[2] { "Partition", "Achievements" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AchievementsResetDate), AchievementsResetDate.Parser, new string[1] { "Date" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AchievementAwardedNotification), AchievementAwardedNotification.Parser, new string[2] { "GameAccountId", "AchievementIds" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DBAchievement), DBAchievement.Parser, new string[2] { "Achievement", "Completion" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(DBAchievements), DBAchievements.Parser, new string[1] { "Achievements" }, null, null, null, null)
		}));
	}
}
