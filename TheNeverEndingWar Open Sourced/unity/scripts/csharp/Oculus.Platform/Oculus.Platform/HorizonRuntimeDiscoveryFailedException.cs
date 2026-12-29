using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x200002B")]
public class HorizonRuntimeDiscoveryFailedException : HorizonException
{
	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x2F659D0", Offset = "0x2F619D0", Length = "0x7C")]
	public HorizonRuntimeDiscoveryFailedException(string context)
		: base(null)
	{
	}
}
