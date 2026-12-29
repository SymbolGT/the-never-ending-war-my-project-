using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DD")]
public struct LogoutCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000820")]
	[field: Token(Token = "0x4001606")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60020BE")]
		[Address(RVA = "0x1BC4F1C", Offset = "0x1BC0F1C", Length = "0x8")]
		get;
		[Token(Token = "0x60020BF")]
		[Address(RVA = "0x1BC4F24", Offset = "0x1BC0F24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000821")]
	[field: Token(Token = "0x4001607")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60020C0")]
		[Address(RVA = "0x1BC4F2C", Offset = "0x1BC0F2C", Length = "0x8")]
		get;
		[Token(Token = "0x60020C1")]
		[Address(RVA = "0x1BC4F34", Offset = "0x1BC0F34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000822")]
	[field: Token(Token = "0x4001608")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60020C2")]
		[Address(RVA = "0x1BC4F3C", Offset = "0x1BC0F3C", Length = "0x8")]
		get;
		[Token(Token = "0x60020C3")]
		[Address(RVA = "0x1BC4F44", Offset = "0x1BC0F44", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60020C4")]
	[Address(RVA = "0x1BC4F4C", Offset = "0x1BC0F4C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60020C5")]
	[Address(RVA = "0x1BC4F54", Offset = "0x1BC0F54", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
