using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000134")]
public struct LeaveSessionRequestedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000120")]
	[field: Token(Token = "0x400047A")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1B561D8", Offset = "0x1B521D8", Length = "0x8")]
		get;
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1B561E0", Offset = "0x1B521E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000121")]
	[field: Token(Token = "0x400047B")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1B561E8", Offset = "0x1B521E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000730")]
		[Address(RVA = "0x1B561F0", Offset = "0x1B521F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000122")]
	[field: Token(Token = "0x400047C")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String SessionName
	{
		[Token(Token = "0x6000731")]
		[Address(RVA = "0x1B561F8", Offset = "0x1B521F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000732")]
		[Address(RVA = "0x1B56200", Offset = "0x1B52200", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000733")]
	[Address(RVA = "0x1B56208", Offset = "0x1B52208", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000734")]
	[Address(RVA = "0x1B56210", Offset = "0x1B52210", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
