using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200012A")]
public class PurchaseList : DeserializableList<Purchase>
{
	[Token(Token = "0x6000522")]
	[Address(RVA = "0x2F95BC0", Offset = "0x2F91BC0", Length = "0x48")]
	public PurchaseList()
	{
		// not recovered: Unmanaged memory load: [3CFBA20]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
