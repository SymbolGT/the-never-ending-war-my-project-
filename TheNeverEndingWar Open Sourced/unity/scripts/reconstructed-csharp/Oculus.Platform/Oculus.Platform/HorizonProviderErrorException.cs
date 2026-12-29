
namespace Oculus.Platform;

[Token(Token = "0x200002D")]
public class HorizonProviderErrorException : HorizonException
{
	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x2F65AC8", Offset = "0x2F61AC8", Length = "0x7C")]
	public HorizonProviderErrorException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F278]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
