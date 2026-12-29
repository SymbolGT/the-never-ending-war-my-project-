using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000347")]
public struct QueryPresenceCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000338")]
	[field: Token(Token = "0x400097F")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x1B7A340", Offset = "0x1B76340", Length = "0x8")]
		get;
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x1B7A348", Offset = "0x1B76348", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000339")]
	[field: Token(Token = "0x4000980")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x1B7A350", Offset = "0x1B76350", Length = "0x8")]
		get;
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x1B7A358", Offset = "0x1B76358", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700033A")]
	[field: Token(Token = "0x4000981")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F1C")]
		[Address(RVA = "0x1B7A360", Offset = "0x1B76360", Length = "0x8")]
		get;
		[Token(Token = "0x6000F1D")]
		[Address(RVA = "0x1B7A368", Offset = "0x1B76368", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700033B")]
	[field: Token(Token = "0x4000982")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x1B7A370", Offset = "0x1B76370", Length = "0x8")]
		get;
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x1B7A378", Offset = "0x1B76378", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F20")]
	[Address(RVA = "0x1B7A380", Offset = "0x1B76380", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000F21")]
	[Address(RVA = "0x1B7A388", Offset = "0x1B76388", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
