using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EE")]
public struct VerifyIdTokenOptions
{
	[Token(Token = "0x1700070D")]
	[field: Token(Token = "0x4001293")]
	[field: FieldOffset(Offset = "0x0")]
	public IdToken? IdToken
	{
		[Token(Token = "0x6001D0A")]
		[Address(RVA = "0x1BB6ECC", Offset = "0x1BB2ECC", Length = "0x14")]
		get;
		[Token(Token = "0x6001D0B")]
		[Address(RVA = "0x1BB6EE0", Offset = "0x1BB2EE0", Length = "0x24")]
		set;
	}
}
