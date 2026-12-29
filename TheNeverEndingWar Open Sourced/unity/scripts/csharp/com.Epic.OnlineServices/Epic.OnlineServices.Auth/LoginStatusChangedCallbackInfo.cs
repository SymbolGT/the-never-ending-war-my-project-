using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DB")]
public struct LoginStatusChangedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700081B")]
	[field: Token(Token = "0x40015FE")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x60020B2")]
		[Address(RVA = "0x1BC4DE8", Offset = "0x1BC0DE8", Length = "0x8")]
		get;
		[Token(Token = "0x60020B3")]
		[Address(RVA = "0x1BC4DF0", Offset = "0x1BC0DF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700081C")]
	[field: Token(Token = "0x40015FF")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60020B4")]
		[Address(RVA = "0x1BC4DF8", Offset = "0x1BC0DF8", Length = "0x8")]
		get;
		[Token(Token = "0x60020B5")]
		[Address(RVA = "0x1BC4E00", Offset = "0x1BC0E00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700081D")]
	[field: Token(Token = "0x4001600")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginStatus PrevStatus
	{
		[Token(Token = "0x60020B6")]
		[Address(RVA = "0x1BC4E08", Offset = "0x1BC0E08", Length = "0x8")]
		get;
		[Token(Token = "0x60020B7")]
		[Address(RVA = "0x1BC4E10", Offset = "0x1BC0E10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700081E")]
	[field: Token(Token = "0x4001601")]
	[field: FieldOffset(Offset = "0x14")]
	public LoginStatus CurrentStatus
	{
		[Token(Token = "0x60020B8")]
		[Address(RVA = "0x1BC4E18", Offset = "0x1BC0E18", Length = "0x8")]
		get;
		[Token(Token = "0x60020B9")]
		[Address(RVA = "0x1BC4E20", Offset = "0x1BC0E20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60020BA")]
	[Address(RVA = "0x1BC4E28", Offset = "0x1BC0E28", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60020BB")]
	[Address(RVA = "0x1BC4E30", Offset = "0x1BC0E30", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
