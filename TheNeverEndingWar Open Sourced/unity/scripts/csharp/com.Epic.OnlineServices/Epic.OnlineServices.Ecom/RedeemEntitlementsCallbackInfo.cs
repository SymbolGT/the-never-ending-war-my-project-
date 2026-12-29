using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000614")]
public struct RedeemEntitlementsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000635")]
	[field: Token(Token = "0x40010CA")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60019CE")]
		[Address(RVA = "0x1BA82F0", Offset = "0x1BA42F0", Length = "0x8")]
		get;
		[Token(Token = "0x60019CF")]
		[Address(RVA = "0x1BA82F8", Offset = "0x1BA42F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000636")]
	[field: Token(Token = "0x40010CB")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60019D0")]
		[Address(RVA = "0x1BA8300", Offset = "0x1BA4300", Length = "0x8")]
		get;
		[Token(Token = "0x60019D1")]
		[Address(RVA = "0x1BA8308", Offset = "0x1BA4308", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000637")]
	[field: Token(Token = "0x40010CC")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019D2")]
		[Address(RVA = "0x1BA8310", Offset = "0x1BA4310", Length = "0x8")]
		get;
		[Token(Token = "0x60019D3")]
		[Address(RVA = "0x1BA8318", Offset = "0x1BA4318", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000638")]
	[field: Token(Token = "0x40010CD")]
	[field: FieldOffset(Offset = "0x18")]
	public uint RedeemedEntitlementIdsCount
	{
		[Token(Token = "0x60019D4")]
		[Address(RVA = "0x1BA8320", Offset = "0x1BA4320", Length = "0x8")]
		get;
		[Token(Token = "0x60019D5")]
		[Address(RVA = "0x1BA8328", Offset = "0x1BA4328", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000639")]
	[field: Token(Token = "0x40010CE")]
	[field: FieldOffset(Offset = "0x1C")]
	public uint PreviouslyRedeemedEntitlementIdsCount
	{
		[Token(Token = "0x60019D6")]
		[Address(RVA = "0x1BA8330", Offset = "0x1BA4330", Length = "0x8")]
		get;
		[Token(Token = "0x60019D7")]
		[Address(RVA = "0x1BA8338", Offset = "0x1BA4338", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700063A")]
	[field: Token(Token = "0x40010CF")]
	[field: FieldOffset(Offset = "0x20")]
	public uint InvalidEntitlementIdsCount
	{
		[Token(Token = "0x60019D8")]
		[Address(RVA = "0x1BA8340", Offset = "0x1BA4340", Length = "0x8")]
		get;
		[Token(Token = "0x60019D9")]
		[Address(RVA = "0x1BA8348", Offset = "0x1BA4348", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60019DA")]
	[Address(RVA = "0x1BA8350", Offset = "0x1BA4350", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60019DB")]
	[Address(RVA = "0x1BA8358", Offset = "0x1BA4358", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
