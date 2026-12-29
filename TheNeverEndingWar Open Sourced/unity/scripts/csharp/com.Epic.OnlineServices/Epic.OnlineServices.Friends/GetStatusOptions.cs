using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200057A")]
public struct GetStatusOptions
{
	[Token(Token = "0x1700056E")]
	[field: Token(Token = "0x4000EE9")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001748")]
		[Address(RVA = "0x1B9E934", Offset = "0x1B9A934", Length = "0x8")]
		get;
		[Token(Token = "0x6001749")]
		[Address(RVA = "0x1B9E93C", Offset = "0x1B9A93C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700056F")]
	[field: Token(Token = "0x4000EEA")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x600174A")]
		[Address(RVA = "0x1B9E944", Offset = "0x1B9A944", Length = "0x8")]
		get;
		[Token(Token = "0x600174B")]
		[Address(RVA = "0x1B9E94C", Offset = "0x1B9A94C", Length = "0x8")]
		set;
	}
}
