using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000A2")]
public static class Entitlements
{
	[Token(Token = "0x600021F")]
	[Address(RVA = "0x2F73F9C", Offset = "0x2F6FF9C", Length = "0x208")]
	public static Request GetIsViewerEntitled()
	{
		return null;
	}

	[Token(Token = "0x6000220")]
	[Address(RVA = "0x2F741A4", Offset = "0x2F701A4", Length = "0x4")]
	public static Request IsUserEntitledToApplication()
	{
		return null;
	}
}
