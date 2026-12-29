using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000330")]
public struct PresenceChangedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000328")]
	[field: Token(Token = "0x4000937")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x1B78658", Offset = "0x1B74658", Length = "0x8")]
		get;
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0x1B78660", Offset = "0x1B74660", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000329")]
	[field: Token(Token = "0x4000938")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0x1B78668", Offset = "0x1B74668", Length = "0x8")]
		get;
		[Token(Token = "0x6000ECD")]
		[Address(RVA = "0x1B78670", Offset = "0x1B74670", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700032A")]
	[field: Token(Token = "0x4000939")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId PresenceUserId
	{
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x1B78678", Offset = "0x1B74678", Length = "0x8")]
		get;
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x1B78680", Offset = "0x1B74680", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000ED0")]
	[Address(RVA = "0x1B78688", Offset = "0x1B74688", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0x1B78690", Offset = "0x1B74690", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
