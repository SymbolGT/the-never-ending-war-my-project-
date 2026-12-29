using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010A")]
public class AssetDetailsList : DeserializableList<AssetDetails>
{
	[Token(Token = "0x6000429")]
	[Address(RVA = "0x2F94A00", Offset = "0x2F90A00", Length = "0x48")]
	public AssetDetailsList()
	{
		// not recovered: Unmanaged memory load: [3CFB9B8]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
