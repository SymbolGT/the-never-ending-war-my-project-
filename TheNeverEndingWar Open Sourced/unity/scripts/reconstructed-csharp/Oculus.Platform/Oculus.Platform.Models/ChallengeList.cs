using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000112")]
public class ChallengeList : DeserializableList<Challenge>
{
	[Token(Token = "0x6000478")]
	[Address(RVA = "0x2F94F04", Offset = "0x2F90F04", Length = "0x48")]
	public ChallengeList()
	{
		// not recovered: Unmanaged memory load: [3CFB9D0]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
