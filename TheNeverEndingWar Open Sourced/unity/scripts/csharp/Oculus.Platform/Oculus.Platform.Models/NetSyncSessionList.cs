using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000143")]
public class NetSyncSessionList : DeserializableList<NetSyncSession>
{
	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x2F96B70", Offset = "0x2F92B70", Length = "0x48")]
	public NetSyncSessionList()
	{
	}
}
