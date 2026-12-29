using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AC")]
public struct ModInfo
{
	[Token(Token = "0x170003B5")]
	[field: Token(Token = "0x4000A8D")]
	[field: FieldOffset(Offset = "0x0")]
	public ModIdentifier[] Mods
	{
		[Token(Token = "0x60010BA")]
		[Address(RVA = "0x1B80D60", Offset = "0x1B7CD60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010BB")]
		[Address(RVA = "0x1B80D68", Offset = "0x1B7CD68", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003B6")]
	[field: Token(Token = "0x4000A8E")]
	[field: FieldOffset(Offset = "0x8")]
	public ModEnumerationType Type
	{
		[Token(Token = "0x60010BC")]
		[Address(RVA = "0x1B80D70", Offset = "0x1B7CD70", Length = "0x8")]
		get;
		[Token(Token = "0x60010BD")]
		[Address(RVA = "0x1B80D78", Offset = "0x1B7CD78", Length = "0x8")]
		set;
	}
}
