using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AA")]
public struct KickCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000292")]
	[field: Token(Token = "0x40007EE")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x1B6F860", Offset = "0x1B6B860", Length = "0x8")]
		get;
		[Token(Token = "0x6000CB7")]
		[Address(RVA = "0x1B6F868", Offset = "0x1B6B868", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000293")]
	[field: Token(Token = "0x40007EF")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x1B6F870", Offset = "0x1B6B870", Length = "0x8")]
		get;
		[Token(Token = "0x6000CB9")]
		[Address(RVA = "0x1B6F878", Offset = "0x1B6B878", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000CBA")]
	[Address(RVA = "0x1B6F880", Offset = "0x1B6B880", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000CBB")]
	[Address(RVA = "0x1B6F888", Offset = "0x1B6B888", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
