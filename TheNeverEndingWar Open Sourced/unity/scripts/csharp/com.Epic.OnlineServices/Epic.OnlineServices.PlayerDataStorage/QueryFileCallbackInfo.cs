using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000389")]
public struct QueryFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000373")]
	[field: Token(Token = "0x4000A04")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001015")]
		[Address(RVA = "0x1B7F958", Offset = "0x1B7B958", Length = "0x8")]
		get;
		[Token(Token = "0x6001016")]
		[Address(RVA = "0x1B7F960", Offset = "0x1B7B960", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000374")]
	[field: Token(Token = "0x4000A05")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001017")]
		[Address(RVA = "0x1B7F968", Offset = "0x1B7B968", Length = "0x8")]
		get;
		[Token(Token = "0x6001018")]
		[Address(RVA = "0x1B7F970", Offset = "0x1B7B970", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000375")]
	[field: Token(Token = "0x4000A06")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001019")]
		[Address(RVA = "0x1B7F978", Offset = "0x1B7B978", Length = "0x8")]
		get;
		[Token(Token = "0x600101A")]
		[Address(RVA = "0x1B7F980", Offset = "0x1B7B980", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x1B7F988", Offset = "0x1B7B988", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x1B7F990", Offset = "0x1B7B990", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
