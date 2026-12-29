using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000AC")]
public struct ShowReportPlayerOptions
{
	[Token(Token = "0x17000095")]
	[field: Token(Token = "0x400031F")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000531")]
		[Address(RVA = "0x1B4DF28", Offset = "0x1B49F28", Length = "0x8")]
		get;
		[Token(Token = "0x6000532")]
		[Address(RVA = "0x1B4DF30", Offset = "0x1B49F30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000096")]
	[field: Token(Token = "0x4000320")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000533")]
		[Address(RVA = "0x1B4DF38", Offset = "0x1B49F38", Length = "0x8")]
		get;
		[Token(Token = "0x6000534")]
		[Address(RVA = "0x1B4DF40", Offset = "0x1B49F40", Length = "0x8")]
		set;
	}
}
