using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000729")]
public struct LogGameRoundEndOptions
{
	[Token(Token = "0x17000737")]
	[field: Token(Token = "0x400137C")]
	[field: FieldOffset(Offset = "0x0")]
	public uint WinningTeamId
	{
		[Token(Token = "0x6001DBE")]
		[Address(RVA = "0x1BBAA48", Offset = "0x1BB6A48", Length = "0x8")]
		get;
		[Token(Token = "0x6001DBF")]
		[Address(RVA = "0x1BBAA50", Offset = "0x1BB6A50", Length = "0x8")]
		set;
	}
}
