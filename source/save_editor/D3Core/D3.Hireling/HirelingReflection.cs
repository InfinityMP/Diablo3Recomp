using System;
using Google.Protobuf.Reflection;

namespace D3.Hireling;

public static class HirelingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static HirelingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg5IaXJlbGluZy5wcm90bxILRDMuSGlyZWxpbmciqAEKBEluZm8SGQoOaGly" + "ZWxpbmdfY2xhc3MYASACKBE6ATASFQoJZ2JpZF9uYW1lGAIgAigPOgItMRIY" + "ChBsZXZlbF9kZXByZWNhdGVkGAMgASgREiwKJGF0dHJpYnV0ZV9leHBlcmll" + "bmNlX25leHRfZGVwcmVjYXRlZBgEIAEoDRIYChBwb3dlcl9rZXlfcGFyYW1z" + "GAUgAygREgwKBGRlYWQYBiACKAgidgoJU2F2ZWREYXRhEiQKCWhpcmVsaW5n" + "cxgBIAMoCzIRLkQzLkhpcmVsaW5nLkluZm8SGgoPYWN0aXZlX2hpcmVsaW5n" + "GAIgAigNOgEwEicKHGF2YWlsYWJsZV9oaXJlbGluZ3NfYml0ZmllbGQYAyAC" + "KA06ATA="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Info), Info.Parser, new string[6] { "HirelingClass", "GbidName", "LevelDeprecated", "AttributeExperienceNextDeprecated", "PowerKeyParams", "Dead" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedData), SavedData.Parser, new string[3] { "Hirelings", "ActiveHireling", "AvailableHirelingsBitfield" }, null, null, null, null)
		}));
	}
}
