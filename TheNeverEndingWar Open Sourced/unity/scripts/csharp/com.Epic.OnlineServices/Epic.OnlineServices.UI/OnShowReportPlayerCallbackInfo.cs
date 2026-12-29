using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000092")]
public struct OnShowReportPlayerCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700006D")]
	[field: Token(Token = "0x40002CB")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x1B4D4C0", Offset = "0x1B494C0", Length = "0x8")]
		get;
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x1B4D4C8", Offset = "0x1B494C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700006E")]
	[field: Token(Token = "0x40002CC")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x1B4D4D0", Offset = "0x1B494D0", Length = "0x8")]
		get;
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x1B4D4D8", Offset = "0x1B494D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700006F")]
	[field: Token(Token = "0x40002CD")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x1B4D4E0", Offset = "0x1B494E0", Length = "0x8")]
		get;
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x1B4D4E8", Offset = "0x1B494E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000070")]
	[field: Token(Token = "0x40002CE")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x1B4D4F0", Offset = "0x1B494F0", Length = "0x8")]
		get;
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x1B4D4F8", Offset = "0x1B494F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1B4D500", Offset = "0x1B49500", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1B4D508", Offset = "0x1B49508", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
