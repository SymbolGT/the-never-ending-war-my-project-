using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000034")]
public class HorizonSessionClosedException : HorizonException
{
	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x2F65E2C", Offset = "0x2F61E2C", Length = "0x7C")]
	public HorizonSessionClosedException(string context)
		: base(null)
	{
	}
}
