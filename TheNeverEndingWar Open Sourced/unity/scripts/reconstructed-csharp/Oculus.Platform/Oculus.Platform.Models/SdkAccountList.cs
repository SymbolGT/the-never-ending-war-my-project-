using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000159")]
public class SdkAccountList : DeserializableList<SdkAccount>
{
	[Token(Token = "0x6000668")]
	[Address(RVA = "0x2F97668", Offset = "0x2F93668", Length = "0x48")]
	public SdkAccountList()
	{
		// not recovered: Unmanaged memory load: [3CFBA28]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
