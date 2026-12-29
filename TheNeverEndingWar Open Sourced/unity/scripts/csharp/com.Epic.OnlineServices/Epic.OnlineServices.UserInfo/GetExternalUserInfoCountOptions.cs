using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000039")]
public struct GetExternalUserInfoCountOptions
{
	[Token(Token = "0x17000027")]
	[field: Token(Token = "0x40001A4")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0x1B484B4", Offset = "0x1B444B4", Length = "0x8")]
		get;
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0x1B484BC", Offset = "0x1B444BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000028")]
	[field: Token(Token = "0x40001A5")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x1B484C4", Offset = "0x1B444C4", Length = "0x8")]
		get;
		[Token(Token = "0x60003A8")]
		[Address(RVA = "0x1B484CC", Offset = "0x1B444CC", Length = "0x8")]
		set;
	}
}
