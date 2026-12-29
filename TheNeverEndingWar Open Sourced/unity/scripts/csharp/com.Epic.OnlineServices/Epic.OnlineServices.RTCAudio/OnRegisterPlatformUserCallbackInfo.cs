using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000254")]
public struct OnRegisterPlatformUserCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000228")]
	[field: Token(Token = "0x40006F0")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000B43")]
		[Address(RVA = "0x1B68DF4", Offset = "0x1B64DF4", Length = "0x8")]
		get;
		[Token(Token = "0x6000B44")]
		[Address(RVA = "0x1B68DFC", Offset = "0x1B64DFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000229")]
	[field: Token(Token = "0x40006F1")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000B45")]
		[Address(RVA = "0x1B68E04", Offset = "0x1B64E04", Length = "0x8")]
		get;
		[Token(Token = "0x6000B46")]
		[Address(RVA = "0x1B68E0C", Offset = "0x1B64E0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700022A")]
	[field: Token(Token = "0x40006F2")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String PlatformUserId
	{
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0x1B68E14", Offset = "0x1B64E14", Length = "0x8")]
		get;
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0x1B68E1C", Offset = "0x1B64E1C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000B49")]
	[Address(RVA = "0x1B68E24", Offset = "0x1B64E24", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000B4A")]
	[Address(RVA = "0x1B68E2C", Offset = "0x1B64E2C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
