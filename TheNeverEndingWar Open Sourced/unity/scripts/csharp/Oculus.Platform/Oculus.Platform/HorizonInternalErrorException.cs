using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000028")]
public class HorizonInternalErrorException : HorizonException
{
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x2F6585C", Offset = "0x2F6185C", Length = "0x7C")]
	public HorizonInternalErrorException(string context)
		: base(null)
	{
	}
}
