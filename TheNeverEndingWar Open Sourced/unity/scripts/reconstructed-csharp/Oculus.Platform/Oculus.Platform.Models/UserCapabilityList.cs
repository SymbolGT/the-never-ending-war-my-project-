using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200015D")]
public class UserCapabilityList : DeserializableList<UserCapability>
{
	[Token(Token = "0x600068E")]
	[Address(RVA = "0x2F978C0", Offset = "0x2F938C0", Length = "0x48")]
	public UserCapabilityList()
	{
		// not recovered: Unmanaged memory load: [3CFBA40]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
