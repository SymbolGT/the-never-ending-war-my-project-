using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000325")]
public struct JoinGameAcceptedCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700031F")]
	[field: Token(Token = "0x400092A")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000E9E")]
		[Address(RVA = "0x1B77744", Offset = "0x1B73744", Length = "0x8")]
		get;
		[Token(Token = "0x6000E9F")]
		[Address(RVA = "0x1B7774C", Offset = "0x1B7374C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000320")]
	[field: Token(Token = "0x400092B")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String JoinInfo
	{
		[Token(Token = "0x6000EA0")]
		[Address(RVA = "0x1B77754", Offset = "0x1B73754", Length = "0x8")]
		get;
		[Token(Token = "0x6000EA1")]
		[Address(RVA = "0x1B7775C", Offset = "0x1B7375C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000321")]
	[field: Token(Token = "0x400092C")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000EA2")]
		[Address(RVA = "0x1B77764", Offset = "0x1B73764", Length = "0x8")]
		get;
		[Token(Token = "0x6000EA3")]
		[Address(RVA = "0x1B7776C", Offset = "0x1B7376C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000322")]
	[field: Token(Token = "0x400092D")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000EA4")]
		[Address(RVA = "0x1B77774", Offset = "0x1B73774", Length = "0x8")]
		get;
		[Token(Token = "0x6000EA5")]
		[Address(RVA = "0x1B7777C", Offset = "0x1B7377C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000323")]
	[field: Token(Token = "0x400092E")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong UiEventId
	{
		[Token(Token = "0x6000EA6")]
		[Address(RVA = "0x1B77784", Offset = "0x1B73784", Length = "0x8")]
		get;
		[Token(Token = "0x6000EA7")]
		[Address(RVA = "0x1B7778C", Offset = "0x1B7378C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0x1B77794", Offset = "0x1B73794", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0x1B7779C", Offset = "0x1B7379C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
