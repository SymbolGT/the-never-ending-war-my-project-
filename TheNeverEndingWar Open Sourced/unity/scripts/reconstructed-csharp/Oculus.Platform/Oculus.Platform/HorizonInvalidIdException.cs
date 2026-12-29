
namespace Oculus.Platform;

[Token(Token = "0x2000026")]
public class HorizonInvalidIdException : HorizonException
{
	[Token(Token = "0x600009F")]
	[Address(RVA = "0x2F65764", Offset = "0x2F61764", Length = "0x7C")]
	public HorizonInvalidIdException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F260]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
