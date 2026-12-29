using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CE")]
public struct DisconnectedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002BF")]
	[field: Token(Token = "0x400084E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000D48")]
		[Address(RVA = "0x1B71B7C", Offset = "0x1B6DB7C", Length = "0x8")]
		get;
		[Token(Token = "0x6000D49")]
		[Address(RVA = "0x1B71B84", Offset = "0x1B6DB84", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C0")]
	[field: Token(Token = "0x400084F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000D4A")]
		[Address(RVA = "0x1B71B8C", Offset = "0x1B6DB8C", Length = "0x8")]
		get;
		[Token(Token = "0x6000D4B")]
		[Address(RVA = "0x1B71B94", Offset = "0x1B6DB94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C1")]
	[field: Token(Token = "0x4000850")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D4C")]
		[Address(RVA = "0x1B71B9C", Offset = "0x1B6DB9C", Length = "0x8")]
		get;
		[Token(Token = "0x6000D4D")]
		[Address(RVA = "0x1B71BA4", Offset = "0x1B6DBA4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002C2")]
	[field: Token(Token = "0x4000851")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000D4E")]
		[Address(RVA = "0x1B71BAC", Offset = "0x1B6DBAC", Length = "0x8")]
		get;
		[Token(Token = "0x6000D4F")]
		[Address(RVA = "0x1B71BB4", Offset = "0x1B6DBB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000D50")]
	[Address(RVA = "0x1B71BBC", Offset = "0x1B6DBBC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000D51")]
	[Address(RVA = "0x1B71BC4", Offset = "0x1B6DBC4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
