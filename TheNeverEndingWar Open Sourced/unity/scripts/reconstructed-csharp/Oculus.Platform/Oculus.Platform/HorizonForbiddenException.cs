
namespace Oculus.Platform;

[Token(Token = "0x2000032")]
public class HorizonForbiddenException : HorizonException
{
	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x2F65D34", Offset = "0x2F61D34", Length = "0x7C")]
	public HorizonForbiddenException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F238]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
