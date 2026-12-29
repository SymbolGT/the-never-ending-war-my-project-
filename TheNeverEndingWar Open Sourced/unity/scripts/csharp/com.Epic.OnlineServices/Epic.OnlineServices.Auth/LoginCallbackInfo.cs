using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D5")]
public struct LoginCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000810")]
	[field: Token(Token = "0x40015DC")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6002098")]
		[Address(RVA = "0x1BC4A94", Offset = "0x1BC0A94", Length = "0x8")]
		get;
		[Token(Token = "0x6002099")]
		[Address(RVA = "0x1BC4A9C", Offset = "0x1BC0A9C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000811")]
	[field: Token(Token = "0x40015DD")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600209A")]
		[Address(RVA = "0x1BC4AA4", Offset = "0x1BC0AA4", Length = "0x8")]
		get;
		[Token(Token = "0x600209B")]
		[Address(RVA = "0x1BC4AAC", Offset = "0x1BC0AAC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000812")]
	[field: Token(Token = "0x40015DE")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600209C")]
		[Address(RVA = "0x1BC4AB4", Offset = "0x1BC0AB4", Length = "0x8")]
		get;
		[Token(Token = "0x600209D")]
		[Address(RVA = "0x1BC4ABC", Offset = "0x1BC0ABC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000813")]
	[field: Token(Token = "0x40015DF")]
	[field: FieldOffset(Offset = "0x18")]
	public PinGrantInfo? PinGrantInfo
	{
		[Token(Token = "0x600209E")]
		[Address(RVA = "0x1BC4AC4", Offset = "0x1BC0AC4", Length = "0x18")]
		get;
		[Token(Token = "0x600209F")]
		[Address(RVA = "0x1BC4ADC", Offset = "0x1BC0ADC", Length = "0x28")]
		set;
	}

	[Token(Token = "0x17000814")]
	[field: Token(Token = "0x40015E0")]
	[field: FieldOffset(Offset = "0x40")]
	public ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x60020A0")]
		[Address(RVA = "0x1BC4B04", Offset = "0x1BC0B04", Length = "0x8")]
		get;
		[Token(Token = "0x60020A1")]
		[Address(RVA = "0x1BC4B0C", Offset = "0x1BC0B0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000815")]
	[field: Token(Token = "0x40015E1")]
	[field: FieldOffset(Offset = "0x48")]
	public AccountFeatureRestrictedInfo? AccountFeatureRestrictedInfo_DEPRECATED
	{
		[Token(Token = "0x60020A2")]
		[Address(RVA = "0x1BC4B14", Offset = "0x1BC0B14", Length = "0xC")]
		get;
		[Token(Token = "0x60020A3")]
		[Address(RVA = "0x1BC4B20", Offset = "0x1BC0B20", Length = "0x14")]
		set;
	}

	[Token(Token = "0x17000816")]
	[field: Token(Token = "0x40015E2")]
	[field: FieldOffset(Offset = "0x58")]
	public EpicAccountId SelectedAccountId_DEPRECATED
	{
		[Token(Token = "0x60020A4")]
		[Address(RVA = "0x1BC4B34", Offset = "0x1BC0B34", Length = "0x8")]
		get;
		[Token(Token = "0x60020A5")]
		[Address(RVA = "0x1BC4B3C", Offset = "0x1BC0B3C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60020A6")]
	[Address(RVA = "0x1BC4B44", Offset = "0x1BC0B44", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60020A7")]
	[Address(RVA = "0x1BC4B4C", Offset = "0x1BC0B4C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
