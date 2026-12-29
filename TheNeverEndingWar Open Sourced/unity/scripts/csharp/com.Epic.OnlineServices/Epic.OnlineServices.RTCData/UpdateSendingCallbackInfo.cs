using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x2000203")]
public struct UpdateSendingCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001DE")]
	[field: Token(Token = "0x4000661")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000A33")]
		[Address(RVA = "0x1B64F28", Offset = "0x1B60F28", Length = "0x8")]
		get;
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x1B64F30", Offset = "0x1B60F30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001DF")]
	[field: Token(Token = "0x4000662")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x1B64F38", Offset = "0x1B60F38", Length = "0x8")]
		get;
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x1B64F40", Offset = "0x1B60F40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001E0")]
	[field: Token(Token = "0x4000663")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A37")]
		[Address(RVA = "0x1B64F48", Offset = "0x1B60F48", Length = "0x8")]
		get;
		[Token(Token = "0x6000A38")]
		[Address(RVA = "0x1B64F50", Offset = "0x1B60F50", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001E1")]
	[field: Token(Token = "0x4000664")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A39")]
		[Address(RVA = "0x1B64F58", Offset = "0x1B60F58", Length = "0x8")]
		get;
		[Token(Token = "0x6000A3A")]
		[Address(RVA = "0x1B64F60", Offset = "0x1B60F60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001E2")]
	[field: Token(Token = "0x4000665")]
	[field: FieldOffset(Offset = "0x20")]
	public bool DataEnabled
	{
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x1B64F68", Offset = "0x1B60F68", Length = "0x8")]
		get;
		[Token(Token = "0x6000A3C")]
		[Address(RVA = "0x1B64F70", Offset = "0x1B60F70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x1B64F78", Offset = "0x1B60F78", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x1B64F80", Offset = "0x1B60F80", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
