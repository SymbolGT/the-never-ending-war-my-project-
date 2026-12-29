using Cpp2ILInjected;
using UnityEngine.Scripting;

[Preserve]
[Token(Token = "0x2000012")]
public class CursorsJson
{
	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x10")]
	public string before;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x18")]
	public string after;

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x2F5FFFC", Offset = "0x2F5BFFC", Length = "0x8")]
	public CursorsJson()
	{
	}
}
