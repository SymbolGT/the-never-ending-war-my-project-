using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001B5")]
public struct SessionSearchSetSessionIdOptions
{
	[Token(Token = "0x17000189")]
	[field: Token(Token = "0x4000556")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionId
	{
		[Token(Token = "0x60008EA")]
		[Address(RVA = "0x1B5DFA0", Offset = "0x1B59FA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60008EB")]
		[Address(RVA = "0x1B5DFA8", Offset = "0x1B59FA8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
