using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000800")]
public struct QueryIdTokenOptions
{
	[Token(Token = "0x17000837")]
	[field: Token(Token = "0x4001629")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600213B")]
		[Address(RVA = "0x1BC7A8C", Offset = "0x1BC3A8C", Length = "0x8")]
		get;
		[Token(Token = "0x600213C")]
		[Address(RVA = "0x1BC7A94", Offset = "0x1BC3A94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000838")]
	[field: Token(Token = "0x400162A")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetAccountId
	{
		[Token(Token = "0x600213D")]
		[Address(RVA = "0x1BC7A9C", Offset = "0x1BC3A9C", Length = "0x8")]
		get;
		[Token(Token = "0x600213E")]
		[Address(RVA = "0x1BC7AA4", Offset = "0x1BC3AA4", Length = "0x8")]
		set;
	}
}
