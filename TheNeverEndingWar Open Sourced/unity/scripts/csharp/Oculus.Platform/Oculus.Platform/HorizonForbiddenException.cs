using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000032")]
public class HorizonForbiddenException : HorizonException
{
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x2F65D34", Offset = "0x2F61D34", Length = "0x7C")]
	public HorizonForbiddenException(string context)
		: base(null)
	{
	}
}
