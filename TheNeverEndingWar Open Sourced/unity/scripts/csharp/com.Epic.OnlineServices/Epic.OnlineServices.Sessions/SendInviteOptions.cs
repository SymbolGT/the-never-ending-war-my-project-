using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000176")]
public struct SendInviteOptions
{
	[Token(Token = "0x17000148")]
	[field: Token(Token = "0x40004C3")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x600080D")]
		[Address(RVA = "0x1B5B2C8", Offset = "0x1B572C8", Length = "0x8")]
		get;
		[Token(Token = "0x600080E")]
		[Address(RVA = "0x1B5B2D0", Offset = "0x1B572D0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000149")]
	[field: Token(Token = "0x40004C4")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x1B5B2D8", Offset = "0x1B572D8", Length = "0x8")]
		get;
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x1B5B2E0", Offset = "0x1B572E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700014A")]
	[field: Token(Token = "0x40004C5")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000811")]
		[Address(RVA = "0x1B5B2E8", Offset = "0x1B572E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000812")]
		[Address(RVA = "0x1B5B2F0", Offset = "0x1B572F0", Length = "0x8")]
		set;
	}
}
