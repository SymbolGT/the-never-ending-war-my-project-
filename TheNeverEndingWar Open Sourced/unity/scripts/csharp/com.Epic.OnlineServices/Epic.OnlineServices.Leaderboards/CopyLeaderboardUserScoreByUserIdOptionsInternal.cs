using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F0")]
internal struct CopyLeaderboardUserScoreByUserIdOptionsInternal : ISettable<CopyLeaderboardUserScoreByUserIdOptions>, IDisposable
{
	[Token(Token = "0x4000D93")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D94")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000D95")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_StatName;

	[Token(Token = "0x6001558")]
	[Address(RVA = "0x1B95790", Offset = "0x1B91790", Length = "0x8C")]
	public void Set(ref CopyLeaderboardUserScoreByUserIdOptions other)
	{
	}

	[Token(Token = "0x6001559")]
	[Address(RVA = "0x1B9581C", Offset = "0x1B9181C", Length = "0x64")]
	public void Dispose()
	{
	}
}
