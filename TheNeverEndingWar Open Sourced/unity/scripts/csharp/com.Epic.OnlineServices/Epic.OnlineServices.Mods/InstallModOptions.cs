using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A7")]
public struct InstallModOptions
{
	[Token(Token = "0x170003AD")]
	[field: Token(Token = "0x4000A78")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0x1B80918", Offset = "0x1B7C918", Length = "0x8")]
		get;
		[Token(Token = "0x60010A6")]
		[Address(RVA = "0x1B80920", Offset = "0x1B7C920", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003AE")]
	[field: Token(Token = "0x4000A79")]
	[field: FieldOffset(Offset = "0x8")]
	public ModIdentifier? Mod
	{
		[Token(Token = "0x60010A7")]
		[Address(RVA = "0x1B80928", Offset = "0x1B7C928", Length = "0x18")]
		get;
		[Token(Token = "0x60010A8")]
		[Address(RVA = "0x1B80940", Offset = "0x1B7C940", Length = "0x28")]
		set;
	}

	[Token(Token = "0x170003AF")]
	[field: Token(Token = "0x4000A7A")]
	[field: FieldOffset(Offset = "0x38")]
	public bool RemoveAfterExit
	{
		[Token(Token = "0x60010A9")]
		[Address(RVA = "0x1B80968", Offset = "0x1B7C968", Length = "0x8")]
		get;
		[Token(Token = "0x60010AA")]
		[Address(RVA = "0x1B80970", Offset = "0x1B7C970", Length = "0x8")]
		set;
	}
}
