using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000697")]
public struct DeleteDeviceIdCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006AF")]
	[field: Token(Token = "0x40011E8")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001BB6")]
		[Address(RVA = "0x1BB1654", Offset = "0x1BAD654", Length = "0x8")]
		get;
		[Token(Token = "0x6001BB7")]
		[Address(RVA = "0x1BB165C", Offset = "0x1BAD65C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006B0")]
	[field: Token(Token = "0x40011E9")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001BB8")]
		[Address(RVA = "0x1BB1664", Offset = "0x1BAD664", Length = "0x8")]
		get;
		[Token(Token = "0x6001BB9")]
		[Address(RVA = "0x1BB166C", Offset = "0x1BAD66C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001BBA")]
	[Address(RVA = "0x1BB1674", Offset = "0x1BAD674", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001BBB")]
	[Address(RVA = "0x1BB167C", Offset = "0x1BAD67C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
