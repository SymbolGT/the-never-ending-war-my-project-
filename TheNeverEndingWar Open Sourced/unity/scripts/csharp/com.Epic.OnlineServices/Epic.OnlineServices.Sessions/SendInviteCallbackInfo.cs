using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000174")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000145")]
	[field: Token(Token = "0x40004BF")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000805")]
		[Address(RVA = "0x1B5B1E8", Offset = "0x1B571E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000806")]
		[Address(RVA = "0x1B5B1F0", Offset = "0x1B571F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000146")]
	[field: Token(Token = "0x40004C0")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x1B5B1F8", Offset = "0x1B571F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000808")]
		[Address(RVA = "0x1B5B200", Offset = "0x1B57200", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x1B5B208", Offset = "0x1B57208", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x1B5B210", Offset = "0x1B57210", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
