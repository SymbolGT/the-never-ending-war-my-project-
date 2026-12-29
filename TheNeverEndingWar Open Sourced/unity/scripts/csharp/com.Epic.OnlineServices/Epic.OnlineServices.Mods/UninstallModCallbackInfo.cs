using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BB")]
public struct UninstallModCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170003BB")]
	[field: Token(Token = "0x4000A9E")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60010EE")]
		[Address(RVA = "0x1B828D8", Offset = "0x1B7E8D8", Length = "0x8")]
		get;
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0x1B828E0", Offset = "0x1B7E8E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003BC")]
	[field: Token(Token = "0x4000A9F")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60010F0")]
		[Address(RVA = "0x1B828E8", Offset = "0x1B7E8E8", Length = "0x8")]
		get;
		[Token(Token = "0x60010F1")]
		[Address(RVA = "0x1B828F0", Offset = "0x1B7E8F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003BD")]
	[field: Token(Token = "0x4000AA0")]
	[field: FieldOffset(Offset = "0x10")]
	public object ClientData
	{
		[Token(Token = "0x60010F2")]
		[Address(RVA = "0x1B828F8", Offset = "0x1B7E8F8", Length = "0x8")]
		get;
		[Token(Token = "0x60010F3")]
		[Address(RVA = "0x1B82900", Offset = "0x1B7E900", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003BE")]
	[field: Token(Token = "0x4000AA1")]
	[field: FieldOffset(Offset = "0x18")]
	public ModIdentifier? Mod
	{
		[Token(Token = "0x60010F4")]
		[Address(RVA = "0x1B82908", Offset = "0x1B7E908", Length = "0x18")]
		get;
		[Token(Token = "0x60010F5")]
		[Address(RVA = "0x1B82920", Offset = "0x1B7E920", Length = "0x28")]
		set;
	}

	[Token(Token = "0x60010F6")]
	[Address(RVA = "0x1B82948", Offset = "0x1B7E948", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60010F7")]
	[Address(RVA = "0x1B82950", Offset = "0x1B7E950", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
