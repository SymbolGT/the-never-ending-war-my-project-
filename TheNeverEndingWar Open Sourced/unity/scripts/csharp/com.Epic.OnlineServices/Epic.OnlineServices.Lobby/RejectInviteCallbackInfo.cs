using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D5")]
public struct RejectInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004C8")]
	[field: Token(Token = "0x4000D4E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60014F8")]
		[Address(RVA = "0x1B94D38", Offset = "0x1B90D38", Length = "0x8")]
		get;
		[Token(Token = "0x60014F9")]
		[Address(RVA = "0x1B94D40", Offset = "0x1B90D40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004C9")]
	[field: Token(Token = "0x4000D4F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60014FA")]
		[Address(RVA = "0x1B94D48", Offset = "0x1B90D48", Length = "0x8")]
		get;
		[Token(Token = "0x60014FB")]
		[Address(RVA = "0x1B94D50", Offset = "0x1B90D50", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004CA")]
	[field: Token(Token = "0x4000D50")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String InviteId
	{
		[Token(Token = "0x60014FC")]
		[Address(RVA = "0x1B94D58", Offset = "0x1B90D58", Length = "0x8")]
		get;
		[Token(Token = "0x60014FD")]
		[Address(RVA = "0x1B94D60", Offset = "0x1B90D60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60014FE")]
	[Address(RVA = "0x1B94D68", Offset = "0x1B90D68", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60014FF")]
	[Address(RVA = "0x1B94D70", Offset = "0x1B90D70", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
