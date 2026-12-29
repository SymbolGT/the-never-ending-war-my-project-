using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D8")]
public struct QueryActivePlayerSanctionsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001AC")]
	[field: Token(Token = "0x40005E3")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600097F")]
		[Address(RVA = "0x1B61B5C", Offset = "0x1B5DB5C", Length = "0x8")]
		get;
		[Token(Token = "0x6000980")]
		[Address(RVA = "0x1B61B64", Offset = "0x1B5DB64", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001AD")]
	[field: Token(Token = "0x40005E4")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000981")]
		[Address(RVA = "0x1B61B6C", Offset = "0x1B5DB6C", Length = "0x8")]
		get;
		[Token(Token = "0x6000982")]
		[Address(RVA = "0x1B61B74", Offset = "0x1B5DB74", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001AE")]
	[field: Token(Token = "0x40005E5")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000983")]
		[Address(RVA = "0x1B61B7C", Offset = "0x1B5DB7C", Length = "0x8")]
		get;
		[Token(Token = "0x6000984")]
		[Address(RVA = "0x1B61B84", Offset = "0x1B5DB84", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001AF")]
	[field: Token(Token = "0x40005E6")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000985")]
		[Address(RVA = "0x1B61B8C", Offset = "0x1B5DB8C", Length = "0x8")]
		get;
		[Token(Token = "0x6000986")]
		[Address(RVA = "0x1B61B94", Offset = "0x1B5DB94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0x1B61B9C", Offset = "0x1B5DB9C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000988")]
	[Address(RVA = "0x1B61BA4", Offset = "0x1B5DBA4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
