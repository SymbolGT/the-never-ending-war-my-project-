using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x200002E")]
public class HorizonEntitlementFailureException : HorizonException
{
	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x2F65B44", Offset = "0x2F61B44", Length = "0x7C")]
	public HorizonEntitlementFailureException(string context)
		: base(null)
	{
	}
}
