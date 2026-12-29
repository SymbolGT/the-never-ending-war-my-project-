
namespace Oculus.Platform;

[Token(Token = "0x200002C")]
public class HorizonRateLimitExceededException : HorizonException
{
	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x2F65A4C", Offset = "0x2F61A4C", Length = "0x7C")]
	public HorizonRateLimitExceededException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F280]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
