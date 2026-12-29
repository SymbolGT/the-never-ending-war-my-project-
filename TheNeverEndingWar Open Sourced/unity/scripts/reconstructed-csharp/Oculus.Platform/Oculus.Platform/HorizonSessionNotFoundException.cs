
namespace Oculus.Platform;

[Token(Token = "0x2000029")]
public class HorizonSessionNotFoundException : HorizonException
{
	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x2F658D8", Offset = "0x2F618D8", Length = "0x7C")]
	public HorizonSessionNotFoundException(string context)
	{
		// not recovered: Unmanaged memory load: [3D1F298]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B18]
		base._002Ector((string)obj + context + (string)0);
	}
}
