using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F6")]
public struct RoomBeforeJoinCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002EC")]
	[field: Token(Token = "0x40008B7")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0x1B756D8", Offset = "0x1B716D8", Length = "0x8")]
		get;
		[Token(Token = "0x6000DFA")]
		[Address(RVA = "0x1B756E0", Offset = "0x1B716E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002ED")]
	[field: Token(Token = "0x40008B8")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0x1B756E8", Offset = "0x1B716E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0x1B756F0", Offset = "0x1B716F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002EE")]
	[field: Token(Token = "0x40008B9")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000DFD")]
		[Address(RVA = "0x1B756F8", Offset = "0x1B716F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0x1B75700", Offset = "0x1B71700", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000DFF")]
	[Address(RVA = "0x1B75708", Offset = "0x1B71708", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000E00")]
	[Address(RVA = "0x1B75710", Offset = "0x1B71710", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
