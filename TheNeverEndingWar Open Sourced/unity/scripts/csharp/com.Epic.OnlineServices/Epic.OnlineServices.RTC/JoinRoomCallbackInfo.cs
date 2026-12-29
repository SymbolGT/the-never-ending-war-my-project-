using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002D0")]
public struct JoinRoomCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002C4")]
	[field: Token(Token = "0x4000856")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000D54")]
		[Address(RVA = "0x1B71CE0", Offset = "0x1B6DCE0", Length = "0x8")]
		get;
		[Token(Token = "0x6000D55")]
		[Address(RVA = "0x1B71CE8", Offset = "0x1B6DCE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C5")]
	[field: Token(Token = "0x4000857")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000D56")]
		[Address(RVA = "0x1B71CF0", Offset = "0x1B6DCF0", Length = "0x8")]
		get;
		[Token(Token = "0x6000D57")]
		[Address(RVA = "0x1B71CF8", Offset = "0x1B6DCF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C6")]
	[field: Token(Token = "0x4000858")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D58")]
		[Address(RVA = "0x1B71D00", Offset = "0x1B6DD00", Length = "0x8")]
		get;
		[Token(Token = "0x6000D59")]
		[Address(RVA = "0x1B71D08", Offset = "0x1B6DD08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C7")]
	[field: Token(Token = "0x4000859")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D5A")]
		[Address(RVA = "0x1B71D10", Offset = "0x1B6DD10", Length = "0x8")]
		get;
		[Token(Token = "0x6000D5B")]
		[Address(RVA = "0x1B71D18", Offset = "0x1B6DD18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C8")]
	[field: Token(Token = "0x400085A")]
	[field: FieldOffset(Offset = "0x20")]
	public Option[] RoomOptions
	{
		[Token(Token = "0x6000D5C")]
		[Address(RVA = "0x1B71D20", Offset = "0x1B6DD20", Length = "0x8")]
		get;
		[Token(Token = "0x6000D5D")]
		[Address(RVA = "0x1B71D28", Offset = "0x1B6DD28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0x1B71D30", Offset = "0x1B6DD30", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0x1B71D38", Offset = "0x1B6DD38", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
