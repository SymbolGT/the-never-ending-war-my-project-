using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003C1")]
public struct UpdateModOptions
{
	[Token(Token = "0x170003C7")]
	[field: Token(Token = "0x4000AB3")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600110C")]
		[Address(RVA = "0x1B82D1C", Offset = "0x1B7ED1C", Length = "0x8")]
		get;
		[Token(Token = "0x600110D")]
		[Address(RVA = "0x1B82D24", Offset = "0x1B7ED24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003C8")]
	[field: Token(Token = "0x4000AB4")]
	[field: FieldOffset(Offset = "0x8")]
	public ModIdentifier? Mod
	{
		[Token(Token = "0x600110E")]
		[Address(RVA = "0x1B82D2C", Offset = "0x1B7ED2C", Length = "0x18")]
		get;
		[Token(Token = "0x600110F")]
		[Address(RVA = "0x1B82D44", Offset = "0x1B7ED44", Length = "0x28")]
		set;
	}
}
