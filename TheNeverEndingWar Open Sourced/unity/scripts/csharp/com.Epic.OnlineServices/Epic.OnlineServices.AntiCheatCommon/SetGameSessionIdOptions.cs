using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200074B")]
public struct SetGameSessionIdOptions
{
	[Token(Token = "0x17000783")]
	[field: Token(Token = "0x400141B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String GameSessionId
	{
		[Token(Token = "0x6001E78")]
		[Address(RVA = "0x1BBB718", Offset = "0x1BB7718", Length = "0x8")]
		get;
		[Token(Token = "0x6001E79")]
		[Address(RVA = "0x1BBB720", Offset = "0x1BB7720", Length = "0x8")]
		set;
	}
}
