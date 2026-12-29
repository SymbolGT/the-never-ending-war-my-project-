using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004A")]
public struct QueryUserInfoByExternalAccountCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000034")]
	[field: Token(Token = "0x40001BC")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x1B495E8", Offset = "0x1B455E8", Length = "0x8")]
		get;
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x1B495F0", Offset = "0x1B455F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000035")]
	[field: Token(Token = "0x40001BD")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x1B495F8", Offset = "0x1B455F8", Length = "0x8")]
		get;
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x1B49600", Offset = "0x1B45600", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000036")]
	[field: Token(Token = "0x40001BE")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x1B49608", Offset = "0x1B45608", Length = "0x8")]
		get;
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x1B49610", Offset = "0x1B45610", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000037")]
	[field: Token(Token = "0x40001BF")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String ExternalAccountId
	{
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x1B49618", Offset = "0x1B45618", Length = "0x8")]
		get;
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x1B49620", Offset = "0x1B45620", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000038")]
	[field: Token(Token = "0x40001C0")]
	[field: FieldOffset(Offset = "0x20")]
	public ExternalAccountType AccountType
	{
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x1B49628", Offset = "0x1B45628", Length = "0x8")]
		get;
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x1B49630", Offset = "0x1B45630", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000039")]
	[field: Token(Token = "0x40001C1")]
	[field: FieldOffset(Offset = "0x28")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x1B49638", Offset = "0x1B45638", Length = "0x8")]
		get;
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x1B49640", Offset = "0x1B45640", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x1B49648", Offset = "0x1B45648", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x1B49650", Offset = "0x1B45650", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
