using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000052")]
public struct UserInfoData
{
	[Token(Token = "0x17000045")]
	[field: Token(Token = "0x40001DC")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId UserId
	{
		[Token(Token = "0x6000409")]
		[Address(RVA = "0x1B49B10", Offset = "0x1B45B10", Length = "0x8")]
		get;
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x1B49B18", Offset = "0x1B45B18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000046")]
	[field: Token(Token = "0x40001DD")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String Country
	{
		[Token(Token = "0x600040B")]
		[Address(RVA = "0x1B49B20", Offset = "0x1B45B20", Length = "0x8")]
		get;
		[Token(Token = "0x600040C")]
		[Address(RVA = "0x1B49B28", Offset = "0x1B45B28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000047")]
	[field: Token(Token = "0x40001DE")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String DisplayName
	{
		[Token(Token = "0x600040D")]
		[Address(RVA = "0x1B49B30", Offset = "0x1B45B30", Length = "0x8")]
		get;
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x1B49B38", Offset = "0x1B45B38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000048")]
	[field: Token(Token = "0x40001DF")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String PreferredLanguage
	{
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x1B49B40", Offset = "0x1B45B40", Length = "0x8")]
		get;
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x1B49B48", Offset = "0x1B45B48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000049")]
	[field: Token(Token = "0x40001E0")]
	[field: FieldOffset(Offset = "0x20")]
	public Utf8String Nickname
	{
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x1B49B50", Offset = "0x1B45B50", Length = "0x8")]
		get;
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x1B49B58", Offset = "0x1B45B58", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700004A")]
	[field: Token(Token = "0x40001E1")]
	[field: FieldOffset(Offset = "0x28")]
	public Utf8String DisplayNameSanitized
	{
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x1B49B60", Offset = "0x1B45B60", Length = "0x8")]
		get;
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x1B49B68", Offset = "0x1B45B68", Length = "0x8")]
		set;
	}
}
