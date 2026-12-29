using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000749")]
public struct SetClientDetailsOptions
{
	[Token(Token = "0x17000780")]
	[field: Token(Token = "0x4001414")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001E70")]
		[Address(RVA = "0x1BBB6E4", Offset = "0x1BB76E4", Length = "0x8")]
		get;
		[Token(Token = "0x6001E71")]
		[Address(RVA = "0x1BBB6EC", Offset = "0x1BB76EC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000781")]
	[field: Token(Token = "0x4001415")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatCommonClientFlags ClientFlags
	{
		[Token(Token = "0x6001E72")]
		[Address(RVA = "0x1BBB6F4", Offset = "0x1BB76F4", Length = "0x8")]
		get;
		[Token(Token = "0x6001E73")]
		[Address(RVA = "0x1BBB6FC", Offset = "0x1BB76FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000782")]
	[field: Token(Token = "0x4001416")]
	[field: FieldOffset(Offset = "0xC")]
	public AntiCheatCommonClientInput ClientInputMethod
	{
		[Token(Token = "0x6001E74")]
		[Address(RVA = "0x1BBB704", Offset = "0x1BB7704", Length = "0x8")]
		get;
		[Token(Token = "0x6001E75")]
		[Address(RVA = "0x1BBB70C", Offset = "0x1BB770C", Length = "0x8")]
		set;
	}
}
