using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000118")]
public class ApplicationInviteList : DeserializableList<ApplicationInvite>
{
	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x2F95244", Offset = "0x2F91244", Length = "0x48")]
	public ApplicationInviteList()
	{
		// not recovered: Unmanaged memory load: [3CFB9B0]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
