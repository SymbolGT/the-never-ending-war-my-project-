using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004E8")]
internal struct CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal : ISettable<CopyLeaderboardDefinitionByLeaderboardIdOptions>, IDisposable
{
	[Token(Token = "0x4000D84")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D85")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LeaderboardId;

	[Token(Token = "0x6001544")]
	[Address(RVA = "0x1B95494", Offset = "0x1B91494", Length = "0x7C")]
	public void Set(ref CopyLeaderboardDefinitionByLeaderboardIdOptions other)
	{
	}

	[Token(Token = "0x6001545")]
	[Address(RVA = "0x1B95510", Offset = "0x1B91510", Length = "0x58")]
	public void Dispose()
	{
	}
}
