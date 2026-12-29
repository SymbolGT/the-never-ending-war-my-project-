using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200029A")]
public struct UpdateReceivingVolumeCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000273")]
	[field: Token(Token = "0x40007B1")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x1B6EF1C", Offset = "0x1B6AF1C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x1B6EF24", Offset = "0x1B6AF24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000274")]
	[field: Token(Token = "0x40007B2")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x1B6EF2C", Offset = "0x1B6AF2C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x1B6EF34", Offset = "0x1B6AF34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000275")]
	[field: Token(Token = "0x40007B3")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x1B6EF3C", Offset = "0x1B6AF3C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x1B6EF44", Offset = "0x1B6AF44", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000276")]
	[field: Token(Token = "0x40007B4")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000C6E")]
		[Address(RVA = "0x1B6EF4C", Offset = "0x1B6AF4C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C6F")]
		[Address(RVA = "0x1B6EF54", Offset = "0x1B6AF54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000277")]
	[field: Token(Token = "0x40007B5")]
	[field: FieldOffset(Offset = "0x20")]
	public float Volume
	{
		[Token(Token = "0x6000C70")]
		[Address(RVA = "0x1B6EF5C", Offset = "0x1B6AF5C", Length = "0x8")]
		get;
		[Token(Token = "0x6000C71")]
		[Address(RVA = "0x1B6EF64", Offset = "0x1B6AF64", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000C72")]
	[Address(RVA = "0x1B6EF6C", Offset = "0x1B6AF6C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000C73")]
	[Address(RVA = "0x1B6EF74", Offset = "0x1B6AF74", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
