using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000046")]
public struct QueryUserInfoByDisplayNameCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700002C")]
	[field: Token(Token = "0x40001AD")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x1B49354", Offset = "0x1B45354", Length = "0x8")]
		get;
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x1B4935C", Offset = "0x1B4535C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700002D")]
	[field: Token(Token = "0x40001AE")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x1B49364", Offset = "0x1B45364", Length = "0x8")]
		get;
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x1B4936C", Offset = "0x1B4536C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700002E")]
	[field: Token(Token = "0x40001AF")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x1B49374", Offset = "0x1B45374", Length = "0x8")]
		get;
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x1B4937C", Offset = "0x1B4537C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700002F")]
	[field: Token(Token = "0x40001B0")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x1B49384", Offset = "0x1B45384", Length = "0x8")]
		get;
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x1B4938C", Offset = "0x1B4538C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000030")]
	[field: Token(Token = "0x40001B1")]
	[field: FieldOffset(Offset = "0x20")]
	public Utf8String DisplayName
	{
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x1B49394", Offset = "0x1B45394", Length = "0x8")]
		get;
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x1B4939C", Offset = "0x1B4539C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x1B493A4", Offset = "0x1B453A4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x1B493AC", Offset = "0x1B453AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
