using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000259")]
public struct OnSetInputDeviceSettingsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700022D")]
	[field: Token(Token = "0x40006F7")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0x1B6939C", Offset = "0x1B6539C", Length = "0x8")]
		get;
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x1B693A4", Offset = "0x1B653A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700022E")]
	[field: Token(Token = "0x40006F8")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x1B693AC", Offset = "0x1B653AC", Length = "0x8")]
		get;
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x1B693B4", Offset = "0x1B653B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700022F")]
	[field: Token(Token = "0x40006F9")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RealDeviceId
	{
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x1B693BC", Offset = "0x1B653BC", Length = "0x8")]
		get;
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x1B693C4", Offset = "0x1B653C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000B5D")]
	[Address(RVA = "0x1B693CC", Offset = "0x1B653CC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000B5E")]
	[Address(RVA = "0x1B693D4", Offset = "0x1B653D4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
