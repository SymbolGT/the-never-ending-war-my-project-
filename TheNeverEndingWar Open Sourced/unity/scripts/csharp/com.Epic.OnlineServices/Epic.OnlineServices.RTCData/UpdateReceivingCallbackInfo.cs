using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FF")]
public struct UpdateReceivingCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001D3")]
	[field: Token(Token = "0x400064C")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0x1B64CB0", Offset = "0x1B60CB0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0x1B64CB8", Offset = "0x1B60CB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D4")]
	[field: Token(Token = "0x400064D")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0x1B64CC0", Offset = "0x1B60CC0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A1C")]
		[Address(RVA = "0x1B64CC8", Offset = "0x1B60CC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D5")]
	[field: Token(Token = "0x400064E")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A1D")]
		[Address(RVA = "0x1B64CD0", Offset = "0x1B60CD0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A1E")]
		[Address(RVA = "0x1B64CD8", Offset = "0x1B60CD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D6")]
	[field: Token(Token = "0x400064F")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A1F")]
		[Address(RVA = "0x1B64CE0", Offset = "0x1B60CE0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A20")]
		[Address(RVA = "0x1B64CE8", Offset = "0x1B60CE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D7")]
	[field: Token(Token = "0x4000650")]
	[field: FieldOffset(Offset = "0x20")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000A21")]
		[Address(RVA = "0x1B64CF0", Offset = "0x1B60CF0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A22")]
		[Address(RVA = "0x1B64CF8", Offset = "0x1B60CF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001D8")]
	[field: Token(Token = "0x4000651")]
	[field: FieldOffset(Offset = "0x28")]
	public bool DataEnabled
	{
		[Token(Token = "0x6000A23")]
		[Address(RVA = "0x1B64D00", Offset = "0x1B60D00", Length = "0x8")]
		get;
		[Token(Token = "0x6000A24")]
		[Address(RVA = "0x1B64D08", Offset = "0x1B60D08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x1B64D10", Offset = "0x1B60D10", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x1B64D18", Offset = "0x1B60D18", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
