using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000215")]
public struct AudioBeforeSendCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170001F8")]
	[field: Token(Token = "0x4000698")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x1B658C0", Offset = "0x1B618C0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A7A")]
		[Address(RVA = "0x1B658C8", Offset = "0x1B618C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001F9")]
	[field: Token(Token = "0x4000699")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x1B658D0", Offset = "0x1B618D0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x1B658D8", Offset = "0x1B618D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001FA")]
	[field: Token(Token = "0x400069A")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0x1B658E0", Offset = "0x1B618E0", Length = "0x8")]
		get;
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x1B658E8", Offset = "0x1B618E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001FB")]
	[field: Token(Token = "0x400069B")]
	[field: FieldOffset(Offset = "0x18")]
	public AudioBuffer? Buffer
	{
		[Token(Token = "0x6000A7F")]
		[Address(RVA = "0x1B658F0", Offset = "0x1B618F0", Length = "0x14")]
		get;
		[Token(Token = "0x6000A80")]
		[Address(RVA = "0x1B65904", Offset = "0x1B61904", Length = "0x24")]
		set;
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0x1B65928", Offset = "0x1B61928", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000A82")]
	[Address(RVA = "0x1B65930", Offset = "0x1B61930", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
