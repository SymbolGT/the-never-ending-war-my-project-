using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000098")]
public struct Rect
{
	[Token(Token = "0x17000074")]
	[field: Token(Token = "0x40002D9")]
	[field: FieldOffset(Offset = "0x0")]
	public int X
	{
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x1B4D73C", Offset = "0x1B4973C", Length = "0x8")]
		get;
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x1B4D744", Offset = "0x1B49744", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000075")]
	[field: Token(Token = "0x40002DA")]
	[field: FieldOffset(Offset = "0x4")]
	public int Y
	{
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x1B4D74C", Offset = "0x1B4974C", Length = "0x8")]
		get;
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x1B4D754", Offset = "0x1B49754", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000076")]
	[field: Token(Token = "0x40002DB")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Width
	{
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x1B4D75C", Offset = "0x1B4975C", Length = "0x8")]
		get;
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x1B4D764", Offset = "0x1B49764", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000077")]
	[field: Token(Token = "0x40002DC")]
	[field: FieldOffset(Offset = "0xC")]
	public uint Height
	{
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x1B4D76C", Offset = "0x1B4976C", Length = "0x8")]
		get;
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1B4D774", Offset = "0x1B49774", Length = "0x8")]
		set;
	}
}
