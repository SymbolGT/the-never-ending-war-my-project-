using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000806")]
public struct VerifyIdTokenOptions
{
	[Token(Token = "0x17000851")]
	[field: Token(Token = "0x400165D")]
	[field: FieldOffset(Offset = "0x0")]
	public IdToken? IdToken
	{
		[Token(Token = "0x6002176")]
		[Address(RVA = "0x1BC8260", Offset = "0x1BC4260", Length = "0x14")]
		get;
		[Token(Token = "0x6002177")]
		[Address(RVA = "0x1BC8274", Offset = "0x1BC4274", Length = "0x24")]
		set;
	}
}
