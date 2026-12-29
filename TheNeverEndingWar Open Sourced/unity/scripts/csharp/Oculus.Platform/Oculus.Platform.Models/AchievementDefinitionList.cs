using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x20000FF")]
public class AchievementDefinitionList : DeserializableList<AchievementDefinition>
{
	[Token(Token = "0x60003C8")]
	[Address(RVA = "0x2F94398", Offset = "0x2F90398", Length = "0x48")]
	public AchievementDefinitionList()
	{
	}
}
