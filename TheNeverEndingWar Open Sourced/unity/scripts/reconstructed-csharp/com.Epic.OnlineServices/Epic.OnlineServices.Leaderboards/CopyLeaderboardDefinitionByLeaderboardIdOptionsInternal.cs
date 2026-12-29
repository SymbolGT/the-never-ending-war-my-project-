using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.LeaderboardId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001545")]
	[Address(RVA = "0x1B95510", Offset = "0x1B91510", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
