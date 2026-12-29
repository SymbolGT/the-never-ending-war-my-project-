
namespace Oculus.Platform;

[Token(Token = "0x200002B")]
public class HorizonRuntimeDiscoveryFailedException : HorizonException
{
	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x2F659D0", Offset = "0x2F619D0", Length = "0x7C")]
	public HorizonRuntimeDiscoveryFailedException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F2C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
