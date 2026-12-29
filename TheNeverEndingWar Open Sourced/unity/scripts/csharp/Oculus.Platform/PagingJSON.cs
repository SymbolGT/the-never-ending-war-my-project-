using Cpp2ILInjected;
using UnityEngine.Scripting;

[Preserve]
[Token(Token = "0x2000010")]
public class PagingJSON
{
	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x10")]
	public string next;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x18")]
	public string previous;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x20")]
	public CursorsJson cursors;

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x2F5F74C", Offset = "0x2F5B74C", Length = "0x8")]
	public PagingJSON()
	{
	}
}
