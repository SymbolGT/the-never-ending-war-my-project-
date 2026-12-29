using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002F")]
public struct CopyExternalUserInfoByAccountIdOptions
{
	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x4000181")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x1B47F44", Offset = "0x1B43F44", Length = "0x8")]
		get;
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x1B47F4C", Offset = "0x1B43F4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x4000182")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1B47F54", Offset = "0x1B43F54", Length = "0x8")]
		get;
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1B47F5C", Offset = "0x1B43F5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700001A")]
	[field: Token(Token = "0x4000183")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String AccountId
	{
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x1B47F64", Offset = "0x1B43F64", Length = "0x8")]
		get;
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x1B47F6C", Offset = "0x1B43F6C", Length = "0x8")]
		set;
	}
}
