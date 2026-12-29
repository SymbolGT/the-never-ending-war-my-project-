using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000107")]
public class InstalledApplicationList : DeserializableList<InstalledApplication>
{
	[Token(Token = "0x6000404")]
	[Address(RVA = "0x2F947F0", Offset = "0x2F907F0", Length = "0x48")]
	public InstalledApplicationList()
	{
		// not recovered: Unmanaged memory load: [3CFB9E8]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
