using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CF")]
public struct QueryInvitesCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004BD")]
	[field: Token(Token = "0x4000D3B")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60014DC")]
		[Address(RVA = "0x1B94A24", Offset = "0x1B90A24", Length = "0x8")]
		get;
		[Token(Token = "0x60014DD")]
		[Address(RVA = "0x1B94A2C", Offset = "0x1B90A2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004BE")]
	[field: Token(Token = "0x4000D3C")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60014DE")]
		[Address(RVA = "0x1B94A34", Offset = "0x1B90A34", Length = "0x8")]
		get;
		[Token(Token = "0x60014DF")]
		[Address(RVA = "0x1B94A3C", Offset = "0x1B90A3C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004BF")]
	[field: Token(Token = "0x4000D3D")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60014E0")]
		[Address(RVA = "0x1B94A44", Offset = "0x1B90A44", Length = "0x8")]
		get;
		[Token(Token = "0x60014E1")]
		[Address(RVA = "0x1B94A4C", Offset = "0x1B90A4C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60014E2")]
	[Address(RVA = "0x1B94A54", Offset = "0x1B90A54", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60014E3")]
	[Address(RVA = "0x1B94A5C", Offset = "0x1B90A5C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
