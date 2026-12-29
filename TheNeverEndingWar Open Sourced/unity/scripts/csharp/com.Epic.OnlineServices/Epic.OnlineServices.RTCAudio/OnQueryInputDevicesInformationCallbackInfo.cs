using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024A")]
public struct OnQueryInputDevicesInformationCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000220")]
	[field: Token(Token = "0x40006E6")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0x1B6832C", Offset = "0x1B6432C", Length = "0x8")]
		get;
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0x1B68334", Offset = "0x1B64334", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000221")]
	[field: Token(Token = "0x40006E7")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x1B6833C", Offset = "0x1B6433C", Length = "0x8")]
		get;
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x1B68344", Offset = "0x1B64344", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000B23")]
	[Address(RVA = "0x1B6834C", Offset = "0x1B6434C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000B24")]
	[Address(RVA = "0x1B68354", Offset = "0x1B64354", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
