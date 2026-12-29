using System;
using Cpp2ILInjected;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000005")]
public static class VersionUtility
{
	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1BD26D8", Offset = "0x1BCE6D8", Length = "0x88")]
	public static bool AreVersionsEqual(Version v1, Version v2)
	{
		return false;
	}
}
