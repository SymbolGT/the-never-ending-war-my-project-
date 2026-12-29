using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025E")]
public struct OnSetOutputDeviceSettingsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000232")]
	[field: Token(Token = "0x40006FE")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x1B69944", Offset = "0x1B65944", Length = "0x8")]
		get;
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0x1B6994C", Offset = "0x1B6594C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000233")]
	[field: Token(Token = "0x40006FF")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000B6D")]
		[Address(RVA = "0x1B69954", Offset = "0x1B65954", Length = "0x8")]
		get;
		[Token(Token = "0x6000B6E")]
		[Address(RVA = "0x1B6995C", Offset = "0x1B6595C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000234")]
	[field: Token(Token = "0x4000700")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RealDeviceId
	{
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0x1B69964", Offset = "0x1B65964", Length = "0x8")]
		get;
		[Token(Token = "0x6000B70")]
		[Address(RVA = "0x1B6996C", Offset = "0x1B6596C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000B71")]
	[Address(RVA = "0x1B69974", Offset = "0x1B65974", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000B72")]
	[Address(RVA = "0x1B6997C", Offset = "0x1B6597C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
