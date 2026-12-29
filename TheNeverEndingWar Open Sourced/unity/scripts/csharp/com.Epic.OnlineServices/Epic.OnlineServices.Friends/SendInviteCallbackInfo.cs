using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200059A")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700058D")]
	[field: Token(Token = "0x4000F1C")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60017C4")]
		[Address(RVA = "0x1BA06E4", Offset = "0x1B9C6E4", Length = "0x8")]
		get;
		[Token(Token = "0x60017C5")]
		[Address(RVA = "0x1BA06EC", Offset = "0x1B9C6EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700058E")]
	[field: Token(Token = "0x4000F1D")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60017C6")]
		[Address(RVA = "0x1BA06F4", Offset = "0x1B9C6F4", Length = "0x8")]
		get;
		[Token(Token = "0x60017C7")]
		[Address(RVA = "0x1BA06FC", Offset = "0x1B9C6FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700058F")]
	[field: Token(Token = "0x4000F1E")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017C8")]
		[Address(RVA = "0x1BA0704", Offset = "0x1B9C704", Length = "0x8")]
		get;
		[Token(Token = "0x60017C9")]
		[Address(RVA = "0x1BA070C", Offset = "0x1B9C70C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000590")]
	[field: Token(Token = "0x4000F1F")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60017CA")]
		[Address(RVA = "0x1BA0714", Offset = "0x1B9C714", Length = "0x8")]
		get;
		[Token(Token = "0x60017CB")]
		[Address(RVA = "0x1BA071C", Offset = "0x1B9C71C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60017CC")]
	[Address(RVA = "0x1BA0724", Offset = "0x1B9C724", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60017CD")]
	[Address(RVA = "0x1BA072C", Offset = "0x1B9C72C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
