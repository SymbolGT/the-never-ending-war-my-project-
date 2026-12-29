using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053A")]
public struct QueryAgeGateCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700052D")]
	[field: Token(Token = "0x4000E3F")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001666")]
		[Address(RVA = "0x1B9AE00", Offset = "0x1B96E00", Length = "0x8")]
		get;
		[Token(Token = "0x6001667")]
		[Address(RVA = "0x1B9AE08", Offset = "0x1B96E08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700052E")]
	[field: Token(Token = "0x4000E40")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001668")]
		[Address(RVA = "0x1B9AE10", Offset = "0x1B96E10", Length = "0x8")]
		get;
		[Token(Token = "0x6001669")]
		[Address(RVA = "0x1B9AE18", Offset = "0x1B96E18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700052F")]
	[field: Token(Token = "0x4000E41")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String CountryCode
	{
		[Token(Token = "0x600166A")]
		[Address(RVA = "0x1B9AE20", Offset = "0x1B96E20", Length = "0x8")]
		get;
		[Token(Token = "0x600166B")]
		[Address(RVA = "0x1B9AE28", Offset = "0x1B96E28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000530")]
	[field: Token(Token = "0x4000E42")]
	[field: FieldOffset(Offset = "0x18")]
	public uint AgeOfConsent
	{
		[Token(Token = "0x600166C")]
		[Address(RVA = "0x1B9AE30", Offset = "0x1B96E30", Length = "0x8")]
		get;
		[Token(Token = "0x600166D")]
		[Address(RVA = "0x1B9AE38", Offset = "0x1B96E38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600166E")]
	[Address(RVA = "0x1B9AE40", Offset = "0x1B96E40", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600166F")]
	[Address(RVA = "0x1B9AE48", Offset = "0x1B96E48", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
