using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E2")]
public struct TransferDeviceIdAccountCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170006F2")]
	[field: Token(Token = "0x4001260")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001CC8")]
		[Address(RVA = "0x1BB6650", Offset = "0x1BB2650", Length = "0x8")]
		get;
		[Token(Token = "0x6001CC9")]
		[Address(RVA = "0x1BB6658", Offset = "0x1BB2658", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006F3")]
	[field: Token(Token = "0x4001261")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001CCA")]
		[Address(RVA = "0x1BB6660", Offset = "0x1BB2660", Length = "0x8")]
		get;
		[Token(Token = "0x6001CCB")]
		[Address(RVA = "0x1BB6668", Offset = "0x1BB2668", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006F4")]
	[field: Token(Token = "0x4001262")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CCC")]
		[Address(RVA = "0x1BB6670", Offset = "0x1BB2670", Length = "0x8")]
		get;
		[Token(Token = "0x6001CCD")]
		[Address(RVA = "0x1BB6678", Offset = "0x1BB2678", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001CCE")]
	[Address(RVA = "0x1BB6680", Offset = "0x1BB2680", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001CCF")]
	[Address(RVA = "0x1BB6688", Offset = "0x1BB2688", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
