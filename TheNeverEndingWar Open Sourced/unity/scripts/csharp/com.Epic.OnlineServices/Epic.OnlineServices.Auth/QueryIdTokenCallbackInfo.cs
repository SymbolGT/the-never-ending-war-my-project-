using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FE")]
public struct QueryIdTokenCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000832")]
	[field: Token(Token = "0x4001621")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600212F")]
		[Address(RVA = "0x1BC7928", Offset = "0x1BC3928", Length = "0x8")]
		get;
		[Token(Token = "0x6002130")]
		[Address(RVA = "0x1BC7930", Offset = "0x1BC3930", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000833")]
	[field: Token(Token = "0x4001622")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002131")]
		[Address(RVA = "0x1BC7938", Offset = "0x1BC3938", Length = "0x8")]
		get;
		[Token(Token = "0x6002132")]
		[Address(RVA = "0x1BC7940", Offset = "0x1BC3940", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000834")]
	[field: Token(Token = "0x4001623")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6002133")]
		[Address(RVA = "0x1BC7948", Offset = "0x1BC3948", Length = "0x8")]
		get;
		[Token(Token = "0x6002134")]
		[Address(RVA = "0x1BC7950", Offset = "0x1BC3950", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000835")]
	[field: Token(Token = "0x4001624")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetAccountId
	{
		[Token(Token = "0x6002135")]
		[Address(RVA = "0x1BC7958", Offset = "0x1BC3958", Length = "0x8")]
		get;
		[Token(Token = "0x6002136")]
		[Address(RVA = "0x1BC7960", Offset = "0x1BC3960", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002137")]
	[Address(RVA = "0x1BC7968", Offset = "0x1BC3968", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002138")]
	[Address(RVA = "0x1BC7970", Offset = "0x1BC3970", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
