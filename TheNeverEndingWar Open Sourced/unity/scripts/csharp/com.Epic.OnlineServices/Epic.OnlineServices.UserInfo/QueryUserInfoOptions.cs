using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000050")]
public struct QueryUserInfoOptions
{
	[Token(Token = "0x17000043")]
	[field: Token(Token = "0x40001D7")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x1B49A10", Offset = "0x1B45A10", Length = "0x8")]
		get;
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x1B49A18", Offset = "0x1B45A18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000044")]
	[field: Token(Token = "0x40001D8")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x1B49A20", Offset = "0x1B45A20", Length = "0x8")]
		get;
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x1B49A28", Offset = "0x1B45A28", Length = "0x8")]
		set;
	}
}
