using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000027")]
public class HorizonEmptyQueueException : HorizonException
{
	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x2F657E0", Offset = "0x2F617E0", Length = "0x7C")]
	public HorizonEmptyQueueException(string context)
		: base(null)
	{
	}
}
