using System;
using Google.Protobuf.Reflection;

namespace D3.GameBalance;

public static class GameBalanceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GameBalanceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChFHYW1lQmFsYW5jZS5wcm90bxIORDMuR2FtZUJhbGFuY2UiOQoGSGFuZGxl" + "Eh0KEWdhbWVfYmFsYW5jZV90eXBlGAEgAigROgItMRIQCgRnYmlkGAIgAigP" + "OgItMSJdChJCaXRQYWNrZWRHYmlkQXJyYXkSEAoIZWxlbWVudHMYASADKA8S" + "EAoIYml0ZmllbGQYAiABKAwSIwobYml0ZmllbGRfbGVhZGluZ19udWxsX2J5" + "dGVzGAMgASgF"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Handle), Handle.Parser, new string[2] { "GameBalanceType", "Gbid" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BitPackedGbidArray), BitPackedGbidArray.Parser, new string[3] { "Elements", "Bitfield", "BitfieldLeadingNullBytes" }, null, null, null, null)
		}));
	}
}
