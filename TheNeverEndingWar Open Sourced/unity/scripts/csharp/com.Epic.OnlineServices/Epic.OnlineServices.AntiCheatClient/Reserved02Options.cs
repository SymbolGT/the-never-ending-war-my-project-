using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200078E")]
public struct Reserved02Options
{
	[Token(Token = "0x170007AE")]
	[field: Token(Token = "0x40014B3")]
	[field: FieldOffset(Offset = "0x0")]
	public long Reserved1
	{
		[Token(Token = "0x6001F45")]
		[Address(RVA = "0x1BBF47C", Offset = "0x1BBB47C", Length = "0x8")]
		get;
		[Token(Token = "0x6001F46")]
		[Address(RVA = "0x1BBF484", Offset = "0x1BBB484", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007AF")]
	[field: Token(Token = "0x40014B4")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Reserved2
	{
		[Token(Token = "0x6001F47")]
		[Address(RVA = "0x1BBF48C", Offset = "0x1BBB48C", Length = "0x8")]
		get;
		[Token(Token = "0x6001F48")]
		[Address(RVA = "0x1BBF494", Offset = "0x1BBB494", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007B0")]
	[field: Token(Token = "0x40014B5")]
	[field: FieldOffset(Offset = "0xC")]
	public uint Reserved3
	{
		[Token(Token = "0x6001F49")]
		[Address(RVA = "0x1BBF49C", Offset = "0x1BBB49C", Length = "0x8")]
		get;
		[Token(Token = "0x6001F4A")]
		[Address(RVA = "0x1BBF4A4", Offset = "0x1BBB4A4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007B1")]
	[field: Token(Token = "0x40014B6")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr Reserved4
	{
		[Token(Token = "0x6001F4B")]
		[Address(RVA = "0x1BBF4AC", Offset = "0x1BBB4AC", Length = "0x8")]
		get;
		[Token(Token = "0x6001F4C")]
		[Address(RVA = "0x1BBF4B4", Offset = "0x1BBB4B4", Length = "0x8")]
		set;
	}
}
