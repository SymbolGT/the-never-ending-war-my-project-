using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000025")]
public class HorizonNotInitializedException : HorizonException
{
	[Token(Token = "0x600009E")]
	[Address(RVA = "0x2F656E8", Offset = "0x2F616E8", Length = "0x7C")]
	public HorizonNotInitializedException(string context)
		: base(null)
	{
	}
}
