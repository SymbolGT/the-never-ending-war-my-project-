using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000743")]
public struct Quat
{
	[Token(Token = "0x17000776")]
	[field: Token(Token = "0x40013FE")]
	[field: FieldOffset(Offset = "0x0")]
	public float w
	{
		[Token(Token = "0x6001E56")]
		[Address(RVA = "0x1BBB4E0", Offset = "0x1BB74E0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E57")]
		[Address(RVA = "0x1BBB4E8", Offset = "0x1BB74E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000777")]
	[field: Token(Token = "0x40013FF")]
	[field: FieldOffset(Offset = "0x4")]
	public float x
	{
		[Token(Token = "0x6001E58")]
		[Address(RVA = "0x1BBB4F0", Offset = "0x1BB74F0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E59")]
		[Address(RVA = "0x1BBB4F8", Offset = "0x1BB74F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000778")]
	[field: Token(Token = "0x4001400")]
	[field: FieldOffset(Offset = "0x8")]
	public float y
	{
		[Token(Token = "0x6001E5A")]
		[Address(RVA = "0x1BBB500", Offset = "0x1BB7500", Length = "0x8")]
		get;
		[Token(Token = "0x6001E5B")]
		[Address(RVA = "0x1BBB508", Offset = "0x1BB7508", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000779")]
	[field: Token(Token = "0x4001401")]
	[field: FieldOffset(Offset = "0xC")]
	public float z
	{
		[Token(Token = "0x6001E5C")]
		[Address(RVA = "0x1BBB510", Offset = "0x1BB7510", Length = "0x8")]
		get;
		[Token(Token = "0x6001E5D")]
		[Address(RVA = "0x1BBB518", Offset = "0x1BB7518", Length = "0x8")]
		set;
	}
}
