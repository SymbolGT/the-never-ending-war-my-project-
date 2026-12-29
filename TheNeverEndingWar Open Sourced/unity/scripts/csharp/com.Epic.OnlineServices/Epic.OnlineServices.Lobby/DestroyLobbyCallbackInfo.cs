using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FC")]
public struct DestroyLobbyCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170003FC")]
	[field: Token(Token = "0x4000B64")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60011BF")]
		[Address(RVA = "0x1B84FC4", Offset = "0x1B80FC4", Length = "0x8")]
		get;
		[Token(Token = "0x60011C0")]
		[Address(RVA = "0x1B84FCC", Offset = "0x1B80FCC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003FD")]
	[field: Token(Token = "0x4000B65")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60011C1")]
		[Address(RVA = "0x1B84FD4", Offset = "0x1B80FD4", Length = "0x8")]
		get;
		[Token(Token = "0x60011C2")]
		[Address(RVA = "0x1B84FDC", Offset = "0x1B80FDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003FE")]
	[field: Token(Token = "0x4000B66")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60011C3")]
		[Address(RVA = "0x1B84FE4", Offset = "0x1B80FE4", Length = "0x8")]
		get;
		[Token(Token = "0x60011C4")]
		[Address(RVA = "0x1B84FEC", Offset = "0x1B80FEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60011C5")]
	[Address(RVA = "0x1B84FF4", Offset = "0x1B80FF4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60011C6")]
	[Address(RVA = "0x1B84FFC", Offset = "0x1B80FFC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
