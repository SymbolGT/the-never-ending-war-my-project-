using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000357")]
public struct DeleteCacheCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700034B")]
	[field: Token(Token = "0x40009AA")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000F52")]
		[Address(RVA = "0x1B7ACD8", Offset = "0x1B76CD8", Length = "0x8")]
		get;
		[Token(Token = "0x6000F53")]
		[Address(RVA = "0x1B7ACE0", Offset = "0x1B76CE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700034C")]
	[field: Token(Token = "0x40009AB")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000F54")]
		[Address(RVA = "0x1B7ACE8", Offset = "0x1B76CE8", Length = "0x8")]
		get;
		[Token(Token = "0x6000F55")]
		[Address(RVA = "0x1B7ACF0", Offset = "0x1B76CF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700034D")]
	[field: Token(Token = "0x40009AC")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F56")]
		[Address(RVA = "0x1B7ACF8", Offset = "0x1B76CF8", Length = "0x8")]
		get;
		[Token(Token = "0x6000F57")]
		[Address(RVA = "0x1B7AD00", Offset = "0x1B76D00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F58")]
	[Address(RVA = "0x1B7AD08", Offset = "0x1B76D08", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000F59")]
	[Address(RVA = "0x1B7AD10", Offset = "0x1B76D10", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
