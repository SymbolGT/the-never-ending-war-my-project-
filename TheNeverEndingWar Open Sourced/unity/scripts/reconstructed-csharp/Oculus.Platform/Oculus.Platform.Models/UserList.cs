using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015B")]
public class UserList : DeserializableList<User>
{
	[Token(Token = "0x6000683")]
	[Address(RVA = "0x2F977D4", Offset = "0x2F937D4", Length = "0x48")]
	public UserList()
	{
		// not recovered: Unmanaged memory load: [3CFBA38]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
