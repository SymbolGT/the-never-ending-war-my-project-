using Cpp2ILInjected;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CD")]
public static class DropdownExtensions
{
	[Token(Token = "0x6000562")]
	[Address(RVA = "0x1E653F0", Offset = "0x1E613F0", Length = "0x1EC")]
	public static bool TryGetSelectedEnum<T>(this Dropdown dropdown, out T selected) where T : struct
	{
		selected = default;
		return false;
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x1E65318", Offset = "0x1E61318", Length = "0xD8")]
	public static T GetSelectedEnum<T>(this Dropdown dropdown) where T : struct
	{
		return default;
	}
}
