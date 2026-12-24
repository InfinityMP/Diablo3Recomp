using System;
using D3.GameBalance;
using Google.Protobuf.Reflection;

namespace D3.AttributeSerializer;

public static class AttributeSerializerReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AttributeSerializerReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChlBdHRyaWJ1dGVTZXJpYWxpemVyLnByb3RvEhZEMy5BdHRyaWJ1dGVTZXJp" + "YWxpemVyGhFHYW1lQmFsYW5jZS5wcm90byIsCg5TYXZlZEF0dHJpYnV0ZRIL" + "CgNrZXkYASACKBESDQoFdmFsdWUYAiACKBEieAoPU2F2ZWRBdHRyaWJ1dGVz" + "EikKCWdiX2hhbmRsZRgBIAEoCzIWLkQzLkdhbWVCYWxhbmNlLkhhbmRsZRI6" + "CgphdHRyaWJ1dGVzGAIgAygLMiYuRDMuQXR0cmlidXRlU2VyaWFsaXplci5T" + "YXZlZEF0dHJpYnV0ZQ=="), new FileDescriptor[1] { GameBalanceReflection.Descriptor }, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(SavedAttribute), SavedAttribute.Parser, new string[2] { "Key", "Value" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SavedAttributes), SavedAttributes.Parser, new string[2] { "GbHandle", "Attributes" }, null, null, null, null)
		}));
	}
}
