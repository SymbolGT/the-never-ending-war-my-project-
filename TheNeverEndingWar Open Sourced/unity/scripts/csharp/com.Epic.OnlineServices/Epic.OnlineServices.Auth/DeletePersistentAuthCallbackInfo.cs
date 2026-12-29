using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CA")]
public struct DeletePersistentAuthCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000801")]
	[field: Token(Token = "0x40015BC")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600206F")]
		[Address(RVA = "0x1BC44E4", Offset = "0x1BC04E4", Length = "0x8")]
		get;
		[Token(Token = "0x6002070")]
		[Address(RVA = "0x1BC44EC", Offset = "0x1BC04EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000802")]
	[field: Token(Token = "0x40015BD")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002071")]
		[Address(RVA = "0x1BC44F4", Offset = "0x1BC04F4", Length = "0x8")]
		get;
		[Token(Token = "0x6002072")]
		[Address(RVA = "0x1BC44FC", Offset = "0x1BC04FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002073")]
	[Address(RVA = "0x1BC4504", Offset = "0x1BC0504", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002074")]
	[Address(RVA = "0x1BC450C", Offset = "0x1BC050C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
