using System;
using D3.GameBalance;
using Google.Protobuf.Reflection;

namespace D3.ItemCrafting;

public static class ItemCraftingReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ItemCraftingReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJJdGVtQ3JhZnRpbmcucHJvdG8SD0QzLkl0ZW1DcmFmdGluZxoRR2FtZUJh" + "bGFuY2UucHJvdG8iqQEKC0NyYWZ0ZXJEYXRhEg8KB3JlY2lwZXMYASADKA8S" + "JQodZGVwcmVjYXRlZF9hdmFpbGFibGVfZW5jaGFudHMYAiADKA8SDQoFbGV2" + "ZWwYAyACKAUSFAoMY29vbGRvd25fZW5kGAQgASgQEhgKEHJlY2lwZXNfYml0" + "ZmllbGQYBSABKAwSIwobYml0ZmllbGRfbGVhZGluZ19udWxsX2J5dGVzGAYg" + "ASgFIi4KFUNyYWZ0ZXJEZXZpbHNIYW5kRGF0YRIVCg11bmxvY2tlZF9zZXRz" + "GAEgAygPIpYCChBDcmFmdGVyU2F2ZWREYXRhEjIKDGNyYWZ0ZXJfZGF0YRgB" + "IAMoCzIcLkQzLkl0ZW1DcmFmdGluZy5DcmFmdGVyRGF0YRI5Cg10cmFuc21v" + "Z19kYXRhGAIgASgLMiIuRDMuR2FtZUJhbGFuY2UuQml0UGFja2VkR2JpZEFy" + "cmF5EksKG2RlcHJlY2F0ZWRfZGV2aWxzX2hhbmRfZGF0YRgDIAEoCzImLkQz" + "Lkl0ZW1DcmFmdGluZy5DcmFmdGVyRGV2aWxzSGFuZERhdGESRgoaZXh0cmFj" + "dGVkX2xlZ2VuZGFyaWVzX2RhdGEYBCABKAsyIi5EMy5HYW1lQmFsYW5jZS5C" + "aXRQYWNrZWRHYmlkQXJyYXk="), new FileDescriptor[1] { GameBalanceReflection.Descriptor }, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(CrafterData), CrafterData.Parser, new string[6] { "Recipes", "DeprecatedAvailableEnchants", "Level", "CooldownEnd", "RecipesBitfield", "BitfieldLeadingNullBytes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrafterDevilsHandData), CrafterDevilsHandData.Parser, new string[1] { "UnlockedSets" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrafterSavedData), CrafterSavedData.Parser, new string[4] { "CrafterData", "TransmogData", "DeprecatedDevilsHandData", "ExtractedLegendariesData" }, null, null, null, null)
		}));
	}
}
