using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000155")]
public class LinkedAccountList : DeserializableList<LinkedAccount>
{
	[Token(Token = "0x6000647")]
	[Address(RVA = "0x2F97424", Offset = "0x2F93424", Length = "0x48")]
	public LinkedAccountList()
	{
		// not recovered: Unmanaged memory load: [3CFBA00]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
