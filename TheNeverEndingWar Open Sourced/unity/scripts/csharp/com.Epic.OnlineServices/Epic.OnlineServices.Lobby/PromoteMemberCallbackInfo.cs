using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CB")]
public struct PromoteMemberCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004B6")]
	[field: Token(Token = "0x4000D2E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60014CA")]
		[Address(RVA = "0x1B94864", Offset = "0x1B90864", Length = "0x8")]
		get;
		[Token(Token = "0x60014CB")]
		[Address(RVA = "0x1B9486C", Offset = "0x1B9086C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004B7")]
	[field: Token(Token = "0x4000D2F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60014CC")]
		[Address(RVA = "0x1B94874", Offset = "0x1B90874", Length = "0x8")]
		get;
		[Token(Token = "0x60014CD")]
		[Address(RVA = "0x1B9487C", Offset = "0x1B9087C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004B8")]
	[field: Token(Token = "0x4000D30")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60014CE")]
		[Address(RVA = "0x1B94884", Offset = "0x1B90884", Length = "0x8")]
		get;
		[Token(Token = "0x60014CF")]
		[Address(RVA = "0x1B9488C", Offset = "0x1B9088C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60014D0")]
	[Address(RVA = "0x1B94894", Offset = "0x1B90894", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60014D1")]
	[Address(RVA = "0x1B9489C", Offset = "0x1B9089C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
