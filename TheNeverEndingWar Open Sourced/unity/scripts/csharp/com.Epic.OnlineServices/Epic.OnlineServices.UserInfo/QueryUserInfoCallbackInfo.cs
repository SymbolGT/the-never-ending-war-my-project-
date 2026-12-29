using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004E")]
public struct QueryUserInfoCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700003E")]
	[field: Token(Token = "0x40001CF")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1B498B0", Offset = "0x1B458B0", Length = "0x8")]
		get;
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x1B498B8", Offset = "0x1B458B8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700003F")]
	[field: Token(Token = "0x40001D0")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x1B498C0", Offset = "0x1B458C0", Length = "0x8")]
		get;
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x1B498C8", Offset = "0x1B458C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000040")]
	[field: Token(Token = "0x40001D1")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x1B498D0", Offset = "0x1B458D0", Length = "0x8")]
		get;
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x1B498D8", Offset = "0x1B458D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000041")]
	[field: Token(Token = "0x40001D2")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x1B498E0", Offset = "0x1B458E0", Length = "0x8")]
		get;
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x1B498E8", Offset = "0x1B458E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x1B498F0", Offset = "0x1B458F0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x1B498F8", Offset = "0x1B458F8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
