using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A9")]
public struct LoginCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006C6")]
	[field: Token(Token = "0x4001219")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001BF6")]
		[Address(RVA = "0x1BB2020", Offset = "0x1BAE020", Length = "0x8")]
		get;
		[Token(Token = "0x6001BF7")]
		[Address(RVA = "0x1BB2028", Offset = "0x1BAE028", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006C7")]
	[field: Token(Token = "0x400121A")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001BF8")]
		[Address(RVA = "0x1BB2030", Offset = "0x1BAE030", Length = "0x8")]
		get;
		[Token(Token = "0x6001BF9")]
		[Address(RVA = "0x1BB2038", Offset = "0x1BAE038", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006C8")]
	[field: Token(Token = "0x400121B")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BFA")]
		[Address(RVA = "0x1BB2040", Offset = "0x1BAE040", Length = "0x8")]
		get;
		[Token(Token = "0x6001BFB")]
		[Address(RVA = "0x1BB2048", Offset = "0x1BAE048", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006C9")]
	[field: Token(Token = "0x400121C")]
	[field: FieldOffset(Offset = "0x18")]
	public ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x6001BFC")]
		[Address(RVA = "0x1BB2050", Offset = "0x1BAE050", Length = "0x8")]
		get;
		[Token(Token = "0x6001BFD")]
		[Address(RVA = "0x1BB2058", Offset = "0x1BAE058", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001BFE")]
	[Address(RVA = "0x1BB2060", Offset = "0x1BAE060", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001BFF")]
	[Address(RVA = "0x1BB2068", Offset = "0x1BAE068", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
