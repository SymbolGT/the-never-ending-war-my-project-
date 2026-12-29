using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D3")]
public struct RTCRoomConnectionChangedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004C2")]
	[field: Token(Token = "0x4000D44")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x60014EA")]
		[Address(RVA = "0x1B94BC0", Offset = "0x1B90BC0", Length = "0x8")]
		get;
		[Token(Token = "0x60014EB")]
		[Address(RVA = "0x1B94BC8", Offset = "0x1B90BC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004C3")]
	[field: Token(Token = "0x4000D45")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60014EC")]
		[Address(RVA = "0x1B94BD0", Offset = "0x1B90BD0", Length = "0x8")]
		get;
		[Token(Token = "0x60014ED")]
		[Address(RVA = "0x1B94BD8", Offset = "0x1B90BD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004C4")]
	[field: Token(Token = "0x4000D46")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60014EE")]
		[Address(RVA = "0x1B94BE0", Offset = "0x1B90BE0", Length = "0x8")]
		get;
		[Token(Token = "0x60014EF")]
		[Address(RVA = "0x1B94BE8", Offset = "0x1B90BE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004C5")]
	[field: Token(Token = "0x4000D47")]
	[field: FieldOffset(Offset = "0x18")]
	public bool IsConnected
	{
		[Token(Token = "0x60014F0")]
		[Address(RVA = "0x1B94BF0", Offset = "0x1B90BF0", Length = "0x8")]
		get;
		[Token(Token = "0x60014F1")]
		[Address(RVA = "0x1B94BF8", Offset = "0x1B90BF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004C6")]
	[field: Token(Token = "0x4000D48")]
	[field: FieldOffset(Offset = "0x1C")]
	public Result DisconnectReason
	{
		[Token(Token = "0x60014F2")]
		[Address(RVA = "0x1B94C00", Offset = "0x1B90C00", Length = "0x8")]
		get;
		[Token(Token = "0x60014F3")]
		[Address(RVA = "0x1B94C08", Offset = "0x1B90C08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60014F4")]
	[Address(RVA = "0x1B94C10", Offset = "0x1B90C10", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60014F5")]
	[Address(RVA = "0x1B94C18", Offset = "0x1B90C18", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
