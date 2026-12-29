using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072F")]
public struct LogPlayerReviveOptions
{
	[Token(Token = "0x1700073E")]
	[field: Token(Token = "0x400138D")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr RevivedPlayerHandle
	{
		[Token(Token = "0x6001DD2")]
		[Address(RVA = "0x1BBAB30", Offset = "0x1BB6B30", Length = "0x8")]
		get;
		[Token(Token = "0x6001DD3")]
		[Address(RVA = "0x1BBAB38", Offset = "0x1BB6B38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700073F")]
	[field: Token(Token = "0x400138E")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ReviverPlayerHandle
	{
		[Token(Token = "0x6001DD4")]
		[Address(RVA = "0x1BBAB40", Offset = "0x1BB6B40", Length = "0x8")]
		get;
		[Token(Token = "0x6001DD5")]
		[Address(RVA = "0x1BBAB48", Offset = "0x1BB6B48", Length = "0x8")]
		set;
	}
}
