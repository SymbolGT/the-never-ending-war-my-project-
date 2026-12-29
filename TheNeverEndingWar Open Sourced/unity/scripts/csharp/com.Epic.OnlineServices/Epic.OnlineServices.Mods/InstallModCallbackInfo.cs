using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A5")]
public struct InstallModCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170003A8")]
	[field: Token(Token = "0x4000A70")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001099")]
		[Address(RVA = "0x1B80750", Offset = "0x1B7C750", Length = "0x8")]
		get;
		[Token(Token = "0x600109A")]
		[Address(RVA = "0x1B80758", Offset = "0x1B7C758", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003A9")]
	[field: Token(Token = "0x4000A71")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600109B")]
		[Address(RVA = "0x1B80760", Offset = "0x1B7C760", Length = "0x8")]
		get;
		[Token(Token = "0x600109C")]
		[Address(RVA = "0x1B80768", Offset = "0x1B7C768", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003AA")]
	[field: Token(Token = "0x4000A72")]
	[field: FieldOffset(Offset = "0x10")]
	public object ClientData
	{
		[Token(Token = "0x600109D")]
		[Address(RVA = "0x1B80770", Offset = "0x1B7C770", Length = "0x8")]
		get;
		[Token(Token = "0x600109E")]
		[Address(RVA = "0x1B80778", Offset = "0x1B7C778", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003AB")]
	[field: Token(Token = "0x4000A73")]
	[field: FieldOffset(Offset = "0x18")]
	public ModIdentifier? Mod
	{
		[Token(Token = "0x600109F")]
		[Address(RVA = "0x1B80780", Offset = "0x1B7C780", Length = "0x18")]
		get;
		[Token(Token = "0x60010A0")]
		[Address(RVA = "0x1B80798", Offset = "0x1B7C798", Length = "0x28")]
		set;
	}

	[Token(Token = "0x60010A1")]
	[Address(RVA = "0x1B807C0", Offset = "0x1B7C7C0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60010A2")]
	[Address(RVA = "0x1B807C8", Offset = "0x1B7C7C8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
