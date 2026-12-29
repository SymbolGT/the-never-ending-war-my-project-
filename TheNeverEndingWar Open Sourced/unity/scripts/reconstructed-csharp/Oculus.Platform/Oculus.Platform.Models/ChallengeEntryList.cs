using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000114")]
public class ChallengeEntryList : DeserializableList<ChallengeEntry>
{
	[Token(Token = "0x6000489")]
	[Address(RVA = "0x2F95020", Offset = "0x2F91020", Length = "0x48")]
	public ChallengeEntryList()
	{
		// not recovered: Unmanaged memory load: [3CFB9D8]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
