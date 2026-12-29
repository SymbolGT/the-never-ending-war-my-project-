using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200011A")]
public class DestinationList : DeserializableList<Destination>
{
	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x2F95330", Offset = "0x2F91330", Length = "0x48")]
	public DestinationList()
	{
	}
}
