using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000101")]
public class AchievementProgressList : DeserializableList<AchievementProgress>
{
	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x2F94494", Offset = "0x2F90494", Length = "0x48")]
	public AchievementProgressList()
	{
	}
}
