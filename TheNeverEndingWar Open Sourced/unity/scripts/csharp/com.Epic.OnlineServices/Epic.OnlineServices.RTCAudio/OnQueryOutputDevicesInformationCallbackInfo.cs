using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024F")]
public struct OnQueryOutputDevicesInformationCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000224")]
	[field: Token(Token = "0x40006EB")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0x1B6888C", Offset = "0x1B6488C", Length = "0x8")]
		get;
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0x1B68894", Offset = "0x1B64894", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000225")]
	[field: Token(Token = "0x40006EC")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0x1B6889C", Offset = "0x1B6489C", Length = "0x8")]
		get;
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x1B688A4", Offset = "0x1B648A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000B35")]
	[Address(RVA = "0x1B688AC", Offset = "0x1B648AC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000B36")]
	[Address(RVA = "0x1B688B4", Offset = "0x1B648B4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
