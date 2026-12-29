using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B3")]
public struct DeleteCacheCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700009B")]
	[field: Token(Token = "0x4000347")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000560")]
		[Address(RVA = "0x1B4F864", Offset = "0x1B4B864", Length = "0x8")]
		get;
		[Token(Token = "0x6000561")]
		[Address(RVA = "0x1B4F86C", Offset = "0x1B4B86C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700009C")]
	[field: Token(Token = "0x4000348")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x1B4F874", Offset = "0x1B4B874", Length = "0x8")]
		get;
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x1B4F87C", Offset = "0x1B4B87C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700009D")]
	[field: Token(Token = "0x4000349")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x1B4F884", Offset = "0x1B4B884", Length = "0x8")]
		get;
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x1B4F88C", Offset = "0x1B4B88C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1B4F894", Offset = "0x1B4B894", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1B4F89C", Offset = "0x1B4B89C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
