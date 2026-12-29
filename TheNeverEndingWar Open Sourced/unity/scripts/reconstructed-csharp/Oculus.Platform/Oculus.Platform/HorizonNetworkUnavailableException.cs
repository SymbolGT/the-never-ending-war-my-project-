
namespace Oculus.Platform;

[Token(Token = "0x2000035")]
public class HorizonNetworkUnavailableException : HorizonException
{
	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x2F65EA8", Offset = "0x2F61EA8", Length = "0x7C")]
	public HorizonNetworkUnavailableException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F2A8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
