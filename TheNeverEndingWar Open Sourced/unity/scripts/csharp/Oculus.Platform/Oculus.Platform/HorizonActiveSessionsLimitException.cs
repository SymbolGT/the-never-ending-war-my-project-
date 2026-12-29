using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x200002A")]
public class HorizonActiveSessionsLimitException : HorizonException
{
	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x2F65954", Offset = "0x2F61954", Length = "0x7C")]
	public HorizonActiveSessionsLimitException(string context)
		: base(null)
	{
	}
}
