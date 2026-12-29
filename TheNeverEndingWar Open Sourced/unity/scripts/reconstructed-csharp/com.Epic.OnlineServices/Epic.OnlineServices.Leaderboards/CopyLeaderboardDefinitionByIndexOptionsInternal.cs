using System;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004E6")]
internal struct CopyLeaderboardDefinitionByIndexOptionsInternal : ISettable<CopyLeaderboardDefinitionByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000D81")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D82")]
	[FieldOffset(Offset = "0x4")]
	private uint m_LeaderboardIndex;

	[Token(Token = "0x6001540")]
	[Address(RVA = "0x1B9546C", Offset = "0x1B9146C", Length = "0x14")]
	public void Set(ref CopyLeaderboardDefinitionByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_LeaderboardIndex = other.LeaderboardIndex__BackingField;
	}

	[Token(Token = "0x6001541")]
	[Address(RVA = "0x1B95480", Offset = "0x1B91480", Length = "0x4")]
	public void Dispose()
	{
	}
}
