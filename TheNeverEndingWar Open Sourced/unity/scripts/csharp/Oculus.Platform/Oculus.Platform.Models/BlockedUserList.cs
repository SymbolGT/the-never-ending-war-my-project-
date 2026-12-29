using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000150")]
public class BlockedUserList : DeserializableList<BlockedUser>
{
	[Token(Token = "0x600062C")]
	[Address(RVA = "0x2F971BC", Offset = "0x2F931BC", Length = "0x48")]
	public BlockedUserList()
	{
	}
}
