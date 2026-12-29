using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000036")]
public class HorizonInvalidConfigException : HorizonException
{
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x2F65F24", Offset = "0x2F61F24", Length = "0x7C")]
	public HorizonInvalidConfigException(string context)
		: base(null)
	{
	}
}
