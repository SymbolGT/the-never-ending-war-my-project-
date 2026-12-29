using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000296")]
public struct UpdateReceivingCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000268")]
	[field: Token(Token = "0x400079C")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000C4E")]
		[Address(RVA = "0x1B6EBF8", Offset = "0x1B6ABF8", Length = "0x8")]
		get;
		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x1B6EC00", Offset = "0x1B6AC00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000269")]
	[field: Token(Token = "0x400079D")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000C50")]
		[Address(RVA = "0x1B6EC08", Offset = "0x1B6AC08", Length = "0x8")]
		get;
		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x1B6EC10", Offset = "0x1B6AC10", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700026A")]
	[field: Token(Token = "0x400079E")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C52")]
		[Address(RVA = "0x1B6EC18", Offset = "0x1B6AC18", Length = "0x8")]
		get;
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0x1B6EC20", Offset = "0x1B6AC20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700026B")]
	[field: Token(Token = "0x400079F")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000C54")]
		[Address(RVA = "0x1B6EC28", Offset = "0x1B6AC28", Length = "0x8")]
		get;
		[Token(Token = "0x6000C55")]
		[Address(RVA = "0x1B6EC30", Offset = "0x1B6AC30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700026C")]
	[field: Token(Token = "0x40007A0")]
	[field: FieldOffset(Offset = "0x20")]
	public ProductUserId ParticipantId
	{
		[Token(Token = "0x6000C56")]
		[Address(RVA = "0x1B6EC38", Offset = "0x1B6AC38", Length = "0x8")]
		get;
		[Token(Token = "0x6000C57")]
		[Address(RVA = "0x1B6EC40", Offset = "0x1B6AC40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700026D")]
	[field: Token(Token = "0x40007A1")]
	[field: FieldOffset(Offset = "0x28")]
	public bool AudioEnabled
	{
		[Token(Token = "0x6000C58")]
		[Address(RVA = "0x1B6EC48", Offset = "0x1B6AC48", Length = "0x8")]
		get;
		[Token(Token = "0x6000C59")]
		[Address(RVA = "0x1B6EC50", Offset = "0x1B6AC50", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000C5A")]
	[Address(RVA = "0x1B6EC58", Offset = "0x1B6AC58", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000C5B")]
	[Address(RVA = "0x1B6EC60", Offset = "0x1B6AC60", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
