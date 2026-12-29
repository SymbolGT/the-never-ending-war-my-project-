using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000030")]
public class HorizonServiceProviderNotFoundException : HorizonException
{
	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x2F65C3C", Offset = "0x2F61C3C", Length = "0x7C")]
	public HorizonServiceProviderNotFoundException(string context)
		: base(null)
	{
	}
}
