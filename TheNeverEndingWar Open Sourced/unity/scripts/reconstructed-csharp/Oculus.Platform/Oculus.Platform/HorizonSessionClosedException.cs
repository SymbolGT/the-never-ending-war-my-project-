
namespace Oculus.Platform;

[Token(Token = "0x2000034")]
public class HorizonSessionClosedException : HorizonException
{
	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x2F65E2C", Offset = "0x2F61E2C", Length = "0x7C")]
	public HorizonSessionClosedException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F290]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
