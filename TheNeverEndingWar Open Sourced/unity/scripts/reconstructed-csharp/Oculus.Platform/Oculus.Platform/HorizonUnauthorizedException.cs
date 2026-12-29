
namespace Oculus.Platform;

[Token(Token = "0x2000031")]
public class HorizonUnauthorizedException : HorizonException
{
	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x2F65CB8", Offset = "0x2F61CB8", Length = "0x7C")]
	public HorizonUnauthorizedException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F2C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
