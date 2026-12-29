
namespace Oculus.Platform;

[Token(Token = "0x200002A")]
public class HorizonActiveSessionsLimitException : HorizonException
{
	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x2F65954", Offset = "0x2F61954", Length = "0x7C")]
	public HorizonActiveSessionsLimitException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F240]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
