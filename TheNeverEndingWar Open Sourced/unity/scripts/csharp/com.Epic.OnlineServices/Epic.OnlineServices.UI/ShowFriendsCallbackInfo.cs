using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A4")]
public struct ShowFriendsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000089")]
	[field: Token(Token = "0x4000309")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x1B4DABC", Offset = "0x1B49ABC", Length = "0x8")]
		get;
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x1B4DAC4", Offset = "0x1B49AC4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700008A")]
	[field: Token(Token = "0x400030A")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x1B4DACC", Offset = "0x1B49ACC", Length = "0x8")]
		get;
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x1B4DAD4", Offset = "0x1B49AD4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700008B")]
	[field: Token(Token = "0x400030B")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x1B4DADC", Offset = "0x1B49ADC", Length = "0x8")]
		get;
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x1B4DAE4", Offset = "0x1B49AE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1B4DAEC", Offset = "0x1B49AEC", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x1B4DAF4", Offset = "0x1B49AF4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
