using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200074D")]
public struct Vec3f
{
	[Token(Token = "0x17000784")]
	[field: Token(Token = "0x400141E")]
	[field: FieldOffset(Offset = "0x0")]
	public float x
	{
		[Token(Token = "0x6001E7C")]
		[Address(RVA = "0x1BBB780", Offset = "0x1BB7780", Length = "0x8")]
		get;
		[Token(Token = "0x6001E7D")]
		[Address(RVA = "0x1BBB788", Offset = "0x1BB7788", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000785")]
	[field: Token(Token = "0x400141F")]
	[field: FieldOffset(Offset = "0x4")]
	public float y
	{
		[Token(Token = "0x6001E7E")]
		[Address(RVA = "0x1BBB790", Offset = "0x1BB7790", Length = "0x8")]
		get;
		[Token(Token = "0x6001E7F")]
		[Address(RVA = "0x1BBB798", Offset = "0x1BB7798", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000786")]
	[field: Token(Token = "0x4001420")]
	[field: FieldOffset(Offset = "0x8")]
	public float z
	{
		[Token(Token = "0x6001E80")]
		[Address(RVA = "0x1BBB7A0", Offset = "0x1BB77A0", Length = "0x8")]
		get;
		[Token(Token = "0x6001E81")]
		[Address(RVA = "0x1BBB7A8", Offset = "0x1BB77A8", Length = "0x8")]
		set;
	}
}
