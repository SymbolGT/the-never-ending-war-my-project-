
namespace Oculus.Platform;

[Token(Token = "0x2000028")]
public class HorizonInternalErrorException : HorizonException
{
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x2F6585C", Offset = "0x2F6185C", Length = "0x7C")]
	public HorizonInternalErrorException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F258]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
