using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000842")]
public struct OnUnlockAchievementsCompleteCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000891")]
	[field: Token(Token = "0x40016FC")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600225B")]
		[Address(RVA = "0x1BCC200", Offset = "0x1BC8200", Length = "0x8")]
		get;
		[Token(Token = "0x600225C")]
		[Address(RVA = "0x1BCC208", Offset = "0x1BC8208", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000892")]
	[field: Token(Token = "0x40016FD")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600225D")]
		[Address(RVA = "0x1BCC210", Offset = "0x1BC8210", Length = "0x8")]
		get;
		[Token(Token = "0x600225E")]
		[Address(RVA = "0x1BCC218", Offset = "0x1BC8218", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000893")]
	[field: Token(Token = "0x40016FE")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId UserId
	{
		[Token(Token = "0x600225F")]
		[Address(RVA = "0x1BCC220", Offset = "0x1BC8220", Length = "0x8")]
		get;
		[Token(Token = "0x6002260")]
		[Address(RVA = "0x1BCC228", Offset = "0x1BC8228", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000894")]
	[field: Token(Token = "0x40016FF")]
	[field: FieldOffset(Offset = "0x18")]
	public uint AchievementsCount
	{
		[Token(Token = "0x6002261")]
		[Address(RVA = "0x1BCC230", Offset = "0x1BC8230", Length = "0x8")]
		get;
		[Token(Token = "0x6002262")]
		[Address(RVA = "0x1BCC238", Offset = "0x1BC8238", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002263")]
	[Address(RVA = "0x1BCC240", Offset = "0x1BC8240", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6002264")]
	[Address(RVA = "0x1BCC248", Offset = "0x1BC8248", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
