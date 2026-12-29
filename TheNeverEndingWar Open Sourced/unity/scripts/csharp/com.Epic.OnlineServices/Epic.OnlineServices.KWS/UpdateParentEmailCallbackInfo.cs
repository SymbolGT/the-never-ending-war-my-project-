using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000546")]
public struct UpdateParentEmailCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000541")]
	[field: Token(Token = "0x4000E65")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600169A")]
		[Address(RVA = "0x1B9B478", Offset = "0x1B97478", Length = "0x8")]
		get;
		[Token(Token = "0x600169B")]
		[Address(RVA = "0x1B9B480", Offset = "0x1B97480", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000542")]
	[field: Token(Token = "0x4000E66")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600169C")]
		[Address(RVA = "0x1B9B488", Offset = "0x1B97488", Length = "0x8")]
		get;
		[Token(Token = "0x600169D")]
		[Address(RVA = "0x1B9B490", Offset = "0x1B97490", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000543")]
	[field: Token(Token = "0x4000E67")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600169E")]
		[Address(RVA = "0x1B9B498", Offset = "0x1B97498", Length = "0x8")]
		get;
		[Token(Token = "0x600169F")]
		[Address(RVA = "0x1B9B4A0", Offset = "0x1B974A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60016A0")]
	[Address(RVA = "0x1B9B4A8", Offset = "0x1B974A8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60016A1")]
	[Address(RVA = "0x1B9B4B0", Offset = "0x1B974B0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
