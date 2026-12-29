using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000511")]
internal struct QueryLeaderboardRanksOptionsInternal : ISettable<QueryLeaderboardRanksOptions>, IDisposable
{
	[Token(Token = "0x4000DE4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DE5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LeaderboardId;

	[Token(Token = "0x4000DE6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60015CD")]
	[Address(RVA = "0x1B9689C", Offset = "0x1B9289C", Length = "0x8C")]
	public void Set(ref QueryLeaderboardRanksOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.LeaderboardId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardRanksOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardRanksOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60015CE")]
	[Address(RVA = "0x1B97C58", Offset = "0x1B93C58", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardRanksOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardRanksOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
