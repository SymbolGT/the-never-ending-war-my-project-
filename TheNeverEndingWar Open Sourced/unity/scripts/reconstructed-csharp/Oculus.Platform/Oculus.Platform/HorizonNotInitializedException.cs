
namespace Oculus.Platform;

[Token(Token = "0x2000025")]
public class HorizonNotInitializedException : HorizonException
{
	[Token(Token = "0x600009E")]
	[Address(RVA = "0x2F656E8", Offset = "0x2F616E8", Length = "0x7C")]
	public HorizonNotInitializedException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F2B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
