
namespace Oculus.Platform;

[Token(Token = "0x200002F")]
public class HorizonRequestNotSupportedException : HorizonException
{
	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x2F65BC0", Offset = "0x2F61BC0", Length = "0x7C")]
	public HorizonRequestNotSupportedException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F288]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
