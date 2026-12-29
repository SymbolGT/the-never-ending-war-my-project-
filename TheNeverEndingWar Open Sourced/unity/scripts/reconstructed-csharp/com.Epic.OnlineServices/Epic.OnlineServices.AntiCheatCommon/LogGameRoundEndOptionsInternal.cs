using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072A")]
internal struct LogGameRoundEndOptionsInternal : ISettable<LogGameRoundEndOptions>, IDisposable
{
	[Token(Token = "0x400137D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400137E")]
	[FieldOffset(Offset = "0x4")]
	private uint m_WinningTeamId;

	[Token(Token = "0x6001DC0")]
	[Address(RVA = "0x1BB7B7C", Offset = "0x1BB3B7C", Length = "0x14")]
	public void Set(ref LogGameRoundEndOptions other)
	{
		m_ApiVersion = 1;
		m_WinningTeamId = other.WinningTeamId__BackingField;
	}

	[Token(Token = "0x6001DC1")]
	[Address(RVA = "0x1BBAA58", Offset = "0x1BB6A58", Length = "0x4")]
	public void Dispose()
	{
	}
}
