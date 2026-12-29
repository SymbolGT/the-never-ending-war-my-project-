using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000026")]
public class HorizonInvalidIdException : HorizonException
{
	[Token(Token = "0x600009F")]
	[Address(RVA = "0x2F65764", Offset = "0x2F61764", Length = "0x7C")]
	public HorizonInvalidIdException(string context)
		: base(null)
	{
	}
}
