using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DF")]
public struct UpdateLobbyCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170004DC")]
	[field: Token(Token = "0x4000D72")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600152A")]
		[Address(RVA = "0x1B95250", Offset = "0x1B91250", Length = "0x8")]
		get;
		[Token(Token = "0x600152B")]
		[Address(RVA = "0x1B95258", Offset = "0x1B91258", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004DD")]
	[field: Token(Token = "0x4000D73")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600152C")]
		[Address(RVA = "0x1B95260", Offset = "0x1B91260", Length = "0x8")]
		get;
		[Token(Token = "0x600152D")]
		[Address(RVA = "0x1B95268", Offset = "0x1B91268", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004DE")]
	[field: Token(Token = "0x4000D74")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600152E")]
		[Address(RVA = "0x1B95270", Offset = "0x1B91270", Length = "0x8")]
		get;
		[Token(Token = "0x600152F")]
		[Address(RVA = "0x1B95278", Offset = "0x1B91278", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001530")]
	[Address(RVA = "0x1B95280", Offset = "0x1B91280", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001531")]
	[Address(RVA = "0x1B95288", Offset = "0x1B91288", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
