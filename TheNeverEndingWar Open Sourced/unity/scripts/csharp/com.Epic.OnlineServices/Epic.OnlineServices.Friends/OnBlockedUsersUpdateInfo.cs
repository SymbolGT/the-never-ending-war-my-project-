using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000582")]
public struct OnBlockedUsersUpdateInfo : ICallbackInfo
{
	[Token(Token = "0x17000572")]
	[field: Token(Token = "0x4000EF0")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6001762")]
		[Address(RVA = "0x1B9F158", Offset = "0x1B9B158", Length = "0x8")]
		get;
		[Token(Token = "0x6001763")]
		[Address(RVA = "0x1B9F160", Offset = "0x1B9B160", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000573")]
	[field: Token(Token = "0x4000EF1")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001764")]
		[Address(RVA = "0x1B9F168", Offset = "0x1B9B168", Length = "0x8")]
		get;
		[Token(Token = "0x6001765")]
		[Address(RVA = "0x1B9F170", Offset = "0x1B9B170", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000574")]
	[field: Token(Token = "0x4000EF2")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6001766")]
		[Address(RVA = "0x1B9F178", Offset = "0x1B9B178", Length = "0x8")]
		get;
		[Token(Token = "0x6001767")]
		[Address(RVA = "0x1B9F180", Offset = "0x1B9B180", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000575")]
	[field: Token(Token = "0x4000EF3")]
	[field: FieldOffset(Offset = "0x18")]
	public bool Blocked
	{
		[Token(Token = "0x6001768")]
		[Address(RVA = "0x1B9F188", Offset = "0x1B9B188", Length = "0x8")]
		get;
		[Token(Token = "0x6001769")]
		[Address(RVA = "0x1B9F190", Offset = "0x1B9B190", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600176A")]
	[Address(RVA = "0x1B9F198", Offset = "0x1B9B198", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600176B")]
	[Address(RVA = "0x1B9F1A0", Offset = "0x1B9B1A0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
