using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051A")]
public struct CreateUserCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000512")]
	[field: Token(Token = "0x4000DFF")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60015E9")]
		[Address(RVA = "0x1B97FBC", Offset = "0x1B93FBC", Length = "0x8")]
		get;
		[Token(Token = "0x60015EA")]
		[Address(RVA = "0x1B97FC4", Offset = "0x1B93FC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000513")]
	[field: Token(Token = "0x4000E00")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60015EB")]
		[Address(RVA = "0x1B97FCC", Offset = "0x1B93FCC", Length = "0x8")]
		get;
		[Token(Token = "0x60015EC")]
		[Address(RVA = "0x1B97FD4", Offset = "0x1B93FD4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000514")]
	[field: Token(Token = "0x4000E01")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60015ED")]
		[Address(RVA = "0x1B97FDC", Offset = "0x1B93FDC", Length = "0x8")]
		get;
		[Token(Token = "0x60015EE")]
		[Address(RVA = "0x1B97FE4", Offset = "0x1B93FE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000515")]
	[field: Token(Token = "0x4000E02")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String KWSUserId
	{
		[Token(Token = "0x60015EF")]
		[Address(RVA = "0x1B97FEC", Offset = "0x1B93FEC", Length = "0x8")]
		get;
		[Token(Token = "0x60015F0")]
		[Address(RVA = "0x1B97FF4", Offset = "0x1B93FF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000516")]
	[field: Token(Token = "0x4000E03")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsMinor
	{
		[Token(Token = "0x60015F1")]
		[Address(RVA = "0x1B97FFC", Offset = "0x1B93FFC", Length = "0x8")]
		get;
		[Token(Token = "0x60015F2")]
		[Address(RVA = "0x1B98004", Offset = "0x1B94004", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60015F3")]
	[Address(RVA = "0x1B9800C", Offset = "0x1B9400C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60015F4")]
	[Address(RVA = "0x1B98014", Offset = "0x1B94014", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
