using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004EE")]
internal struct CopyLeaderboardUserScoreByIndexOptionsInternal : ISettable<CopyLeaderboardUserScoreByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000D8E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D8F")]
	[FieldOffset(Offset = "0x4")]
	private uint m_LeaderboardUserScoreIndex;

	[Token(Token = "0x4000D90")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_StatName;

	[Token(Token = "0x6001552")]
	[Address(RVA = "0x1B95694", Offset = "0x1B91694", Length = "0x84")]
	public void Set(ref CopyLeaderboardUserScoreByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_LeaderboardUserScoreIndex = other.LeaderboardUserScoreIndex__BackingField;
		Helper.Set(other.StatName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001553")]
	[Address(RVA = "0x1B95718", Offset = "0x1B91718", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
