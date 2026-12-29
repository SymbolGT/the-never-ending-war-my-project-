using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000035")]
public class HorizonNetworkUnavailableException : HorizonException
{
	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x2F65EA8", Offset = "0x2F61EA8", Length = "0x7C")]
	public HorizonNetworkUnavailableException(string context)
		: base(null)
	{
	}
}
