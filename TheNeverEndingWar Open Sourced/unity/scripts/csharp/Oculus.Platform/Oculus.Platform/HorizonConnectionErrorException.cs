using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000033")]
public class HorizonConnectionErrorException : HorizonException
{
	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x2F65DB0", Offset = "0x2F61DB0", Length = "0x7C")]
	public HorizonConnectionErrorException(string context)
		: base(null)
	{
	}
}
