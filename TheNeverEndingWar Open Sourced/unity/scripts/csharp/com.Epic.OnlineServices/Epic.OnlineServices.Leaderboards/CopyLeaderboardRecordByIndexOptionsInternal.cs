using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004EA")]
internal struct CopyLeaderboardRecordByIndexOptionsInternal : ISettable<CopyLeaderboardRecordByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000D87")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D88")]
	[FieldOffset(Offset = "0x4")]
	private uint m_LeaderboardRecordIndex;

	[Token(Token = "0x6001548")]
	[Address(RVA = "0x1B95578", Offset = "0x1B91578", Length = "0x14")]
	public void Set(ref CopyLeaderboardRecordByIndexOptions other)
	{
	}

	[Token(Token = "0x6001549")]
	[Address(RVA = "0x1B9558C", Offset = "0x1B9158C", Length = "0x4")]
	public void Dispose()
	{
	}
}
