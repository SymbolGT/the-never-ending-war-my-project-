using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034B")]
public struct SetPresenceCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700033F")]
	[field: Token(Token = "0x400098C")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000F2A")]
		[Address(RVA = "0x1B7A528", Offset = "0x1B76528", Length = "0x8")]
		get;
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0x1B7A530", Offset = "0x1B76530", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000340")]
	[field: Token(Token = "0x400098D")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000F2C")]
		[Address(RVA = "0x1B7A538", Offset = "0x1B76538", Length = "0x8")]
		get;
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0x1B7A540", Offset = "0x1B76540", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000341")]
	[field: Token(Token = "0x400098E")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x1B7A548", Offset = "0x1B76548", Length = "0x8")]
		get;
		[Token(Token = "0x6000F2F")]
		[Address(RVA = "0x1B7A550", Offset = "0x1B76550", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000342")]
	[field: Token(Token = "0x400098F")]
	[field: FieldOffset(Offset = "0x18")]
	public Result RichPresenceResultCode
	{
		[Token(Token = "0x6000F30")]
		[Address(RVA = "0x1B7A558", Offset = "0x1B76558", Length = "0x8")]
		get;
		[Token(Token = "0x6000F31")]
		[Address(RVA = "0x1B7A560", Offset = "0x1B76560", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F32")]
	[Address(RVA = "0x1B7A568", Offset = "0x1B76568", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000F33")]
	[Address(RVA = "0x1B7A570", Offset = "0x1B76570", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
