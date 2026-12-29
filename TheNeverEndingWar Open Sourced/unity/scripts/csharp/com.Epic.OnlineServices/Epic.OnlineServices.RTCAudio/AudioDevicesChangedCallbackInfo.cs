using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000219")]
public struct AudioDevicesChangedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000200")]
	[field: Token(Token = "0x40006A8")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x1B65C6C", Offset = "0x1B61C6C", Length = "0x8")]
		get;
		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x1B65C74", Offset = "0x1B61C74", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000A90")]
	[Address(RVA = "0x1B65C7C", Offset = "0x1B61C7C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000A91")]
	[Address(RVA = "0x1B65C84", Offset = "0x1B61C84", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
