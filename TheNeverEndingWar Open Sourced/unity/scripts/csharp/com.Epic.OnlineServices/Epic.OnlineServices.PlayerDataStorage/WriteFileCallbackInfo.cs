using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000398")]
public struct WriteFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000390")]
	[field: Token(Token = "0x4000A3E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600105D")]
		[Address(RVA = "0x1B800A0", Offset = "0x1B7C0A0", Length = "0x8")]
		get;
		[Token(Token = "0x600105E")]
		[Address(RVA = "0x1B800A8", Offset = "0x1B7C0A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000391")]
	[field: Token(Token = "0x4000A3F")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600105F")]
		[Address(RVA = "0x1B800B0", Offset = "0x1B7C0B0", Length = "0x8")]
		get;
		[Token(Token = "0x6001060")]
		[Address(RVA = "0x1B800B8", Offset = "0x1B7C0B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000392")]
	[field: Token(Token = "0x4000A40")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001061")]
		[Address(RVA = "0x1B800C0", Offset = "0x1B7C0C0", Length = "0x8")]
		get;
		[Token(Token = "0x6001062")]
		[Address(RVA = "0x1B800C8", Offset = "0x1B7C0C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000393")]
	[field: Token(Token = "0x4000A41")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String Filename
	{
		[Token(Token = "0x6001063")]
		[Address(RVA = "0x1B800D0", Offset = "0x1B7C0D0", Length = "0x8")]
		get;
		[Token(Token = "0x6001064")]
		[Address(RVA = "0x1B800D8", Offset = "0x1B7C0D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001065")]
	[Address(RVA = "0x1B800E0", Offset = "0x1B7C0E0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001066")]
	[Address(RVA = "0x1B800E8", Offset = "0x1B7C0E8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
