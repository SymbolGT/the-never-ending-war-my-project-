
namespace Oculus.Platform;

[Token(Token = "0x2000033")]
public class HorizonConnectionErrorException : HorizonException
{
	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x2F65DB0", Offset = "0x2F61DB0", Length = "0x7C")]
	public HorizonConnectionErrorException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F248]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
