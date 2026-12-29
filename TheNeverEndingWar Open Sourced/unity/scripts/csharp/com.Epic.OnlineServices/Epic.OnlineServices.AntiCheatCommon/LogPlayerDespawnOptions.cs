using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072D")]
public struct LogPlayerDespawnOptions
{
	[Token(Token = "0x1700073D")]
	[field: Token(Token = "0x400138A")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr DespawnedPlayerHandle
	{
		[Token(Token = "0x6001DCE")]
		[Address(RVA = "0x1BBAB1C", Offset = "0x1BB6B1C", Length = "0x8")]
		get;
		[Token(Token = "0x6001DCF")]
		[Address(RVA = "0x1BBAB24", Offset = "0x1BB6B24", Length = "0x8")]
		set;
	}
}
