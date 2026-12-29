using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000542")]
public struct RequestPermissionsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700053B")]
	[field: Token(Token = "0x4000E59")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600168A")]
		[Address(RVA = "0x1B9B22C", Offset = "0x1B9722C", Length = "0x8")]
		get;
		[Token(Token = "0x600168B")]
		[Address(RVA = "0x1B9B234", Offset = "0x1B97234", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700053C")]
	[field: Token(Token = "0x4000E5A")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600168C")]
		[Address(RVA = "0x1B9B23C", Offset = "0x1B9723C", Length = "0x8")]
		get;
		[Token(Token = "0x600168D")]
		[Address(RVA = "0x1B9B244", Offset = "0x1B97244", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700053D")]
	[field: Token(Token = "0x4000E5B")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600168E")]
		[Address(RVA = "0x1B9B24C", Offset = "0x1B9724C", Length = "0x8")]
		get;
		[Token(Token = "0x600168F")]
		[Address(RVA = "0x1B9B254", Offset = "0x1B97254", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001690")]
	[Address(RVA = "0x1B9B25C", Offset = "0x1B9725C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001691")]
	[Address(RVA = "0x1B9B264", Offset = "0x1B97264", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
