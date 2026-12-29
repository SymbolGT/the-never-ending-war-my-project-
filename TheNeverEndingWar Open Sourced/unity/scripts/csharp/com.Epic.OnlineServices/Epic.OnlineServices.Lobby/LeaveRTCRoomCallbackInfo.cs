using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000426")]
public struct LeaveRTCRoomCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000444")]
	[field: Token(Token = "0x4000BEE")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001279")]
		[Address(RVA = "0x1B86940", Offset = "0x1B82940", Length = "0x8")]
		get;
		[Token(Token = "0x600127A")]
		[Address(RVA = "0x1B86948", Offset = "0x1B82948", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000445")]
	[field: Token(Token = "0x4000BEF")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600127B")]
		[Address(RVA = "0x1B86950", Offset = "0x1B82950", Length = "0x8")]
		get;
		[Token(Token = "0x600127C")]
		[Address(RVA = "0x1B86958", Offset = "0x1B82958", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000446")]
	[field: Token(Token = "0x4000BF0")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x600127D")]
		[Address(RVA = "0x1B86960", Offset = "0x1B82960", Length = "0x8")]
		get;
		[Token(Token = "0x600127E")]
		[Address(RVA = "0x1B86968", Offset = "0x1B82968", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600127F")]
	[Address(RVA = "0x1B86970", Offset = "0x1B82970", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0x1B86978", Offset = "0x1B82978", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
