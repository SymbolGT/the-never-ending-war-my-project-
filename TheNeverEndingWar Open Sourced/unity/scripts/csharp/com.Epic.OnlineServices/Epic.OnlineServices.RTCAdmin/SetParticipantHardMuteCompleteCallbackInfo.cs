using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BC")]
public struct SetParticipantHardMuteCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002A5")]
	[field: Token(Token = "0x4000817")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x1B711E8", Offset = "0x1B6D1E8", Length = "0x8")]
		get;
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x1B711F0", Offset = "0x1B6D1F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002A6")]
	[field: Token(Token = "0x4000818")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x1B711F8", Offset = "0x1B6D1F8", Length = "0x8")]
		get;
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x1B71200", Offset = "0x1B6D200", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000D07")]
	[Address(RVA = "0x1B71208", Offset = "0x1B6D208", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000D08")]
	[Address(RVA = "0x1B71210", Offset = "0x1B6D210", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
