using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A8")]
public struct ShowNativeProfileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700008E")]
	[field: Token(Token = "0x4000312")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x1B4DCC8", Offset = "0x1B49CC8", Length = "0x8")]
		get;
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x1B4DCD0", Offset = "0x1B49CD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700008F")]
	[field: Token(Token = "0x4000313")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000521")]
		[Address(RVA = "0x1B4DCD8", Offset = "0x1B49CD8", Length = "0x8")]
		get;
		[Token(Token = "0x6000522")]
		[Address(RVA = "0x1B4DCE0", Offset = "0x1B49CE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000090")]
	[field: Token(Token = "0x4000314")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x1B4DCE8", Offset = "0x1B49CE8", Length = "0x8")]
		get;
		[Token(Token = "0x6000524")]
		[Address(RVA = "0x1B4DCF0", Offset = "0x1B49CF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000091")]
	[field: Token(Token = "0x4000315")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x1B4DCF8", Offset = "0x1B49CF8", Length = "0x8")]
		get;
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x1B4DD00", Offset = "0x1B49D00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000527")]
	[Address(RVA = "0x1B4DD08", Offset = "0x1B49D08", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1B4DD10", Offset = "0x1B49D10", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
