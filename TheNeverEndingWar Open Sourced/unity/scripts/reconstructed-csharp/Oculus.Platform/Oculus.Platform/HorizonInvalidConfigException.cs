
namespace Oculus.Platform;

[Token(Token = "0x2000036")]
public class HorizonInvalidConfigException : HorizonException
{
	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x2F65F24", Offset = "0x2F61F24", Length = "0x7C")]
	public HorizonInvalidConfigException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F268]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
