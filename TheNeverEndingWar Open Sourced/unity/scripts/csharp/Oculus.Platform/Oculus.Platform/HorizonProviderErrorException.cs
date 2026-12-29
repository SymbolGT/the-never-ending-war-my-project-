using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x200002D")]
public class HorizonProviderErrorException : HorizonException
{
	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x2F65AC8", Offset = "0x2F61AC8", Length = "0x7C")]
	public HorizonProviderErrorException(string context)
		: base(null)
	{
	}
}
