using Cpp2ILInjected;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000128")]
public class ProductList : DeserializableList<Product>
{
	[Token(Token = "0x6000511")]
	[Address(RVA = "0x2F95AA0", Offset = "0x2F91AA0", Length = "0x48")]
	public ProductList()
	{
	}
}
