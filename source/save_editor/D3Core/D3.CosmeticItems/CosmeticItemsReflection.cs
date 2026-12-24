using System;
using D3.GameBalance;
using Google.Protobuf.Reflection;

namespace D3.CosmeticItems;

public static class CosmeticItemsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CosmeticItemsReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChNDb3NtZXRpY0l0ZW1zLnByb3RvEhBEMy5Db3NtZXRpY0l0ZW1zGhFHYW1l" + "QmFsYW5jZS5wcm90byI1CgxDb3NtZXRpY0l0ZW0SDAoEZ2JpZBgBIAEoDxIX" + "Cg9leHBpcmF0aW9uX3RpbWUYAiABKAMiRwoNQ29zbWV0aWNJdGVtcxI2Cg5j" + "b3NtZXRpY19pdGVtcxgBIAMoCzIeLkQzLkNvc21ldGljSXRlbXMuQ29zbWV0" + "aWNJdGVtIlMKFUNvc21ldGljSXRlbVNhdmVkRGF0YRI6Cg5jb3NtZXRpY19p" + "dGVtcxgBIAEoCzIiLkQzLkdhbWVCYWxhbmNlLkJpdFBhY2tlZEdiaWRBcnJh" + "eQ=="), new FileDescriptor[1] { GameBalanceReflection.Descriptor }, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(CosmeticItem), CosmeticItem.Parser, new string[2] { "Gbid", "ExpirationTime" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CosmeticItems), CosmeticItems.Parser, new string[1] { "CosmeticItems_" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(CosmeticItemSavedData), CosmeticItemSavedData.Parser, new string[1] { "CosmeticItems" }, null, null, null, null)
		}));
	}
}
