using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000610")]
public struct QueryOwnershipTokenCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700062D")]
	[field: Token(Token = "0x40010BA")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60019BA")]
		[Address(RVA = "0x1BA80EC", Offset = "0x1BA40EC", Length = "0x8")]
		get;
		[Token(Token = "0x60019BB")]
		[Address(RVA = "0x1BA80F4", Offset = "0x1BA40F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700062E")]
	[field: Token(Token = "0x40010BB")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60019BC")]
		[Address(RVA = "0x1BA80FC", Offset = "0x1BA40FC", Length = "0x8")]
		get;
		[Token(Token = "0x60019BD")]
		[Address(RVA = "0x1BA8104", Offset = "0x1BA4104", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700062F")]
	[field: Token(Token = "0x40010BC")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019BE")]
		[Address(RVA = "0x1BA810C", Offset = "0x1BA410C", Length = "0x8")]
		get;
		[Token(Token = "0x60019BF")]
		[Address(RVA = "0x1BA8114", Offset = "0x1BA4114", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000630")]
	[field: Token(Token = "0x40010BD")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String OwnershipToken
	{
		[Token(Token = "0x60019C0")]
		[Address(RVA = "0x1BA811C", Offset = "0x1BA411C", Length = "0x8")]
		get;
		[Token(Token = "0x60019C1")]
		[Address(RVA = "0x1BA8124", Offset = "0x1BA4124", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60019C2")]
	[Address(RVA = "0x1BA812C", Offset = "0x1BA412C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60019C3")]
	[Address(RVA = "0x1BA8134", Offset = "0x1BA4134", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
