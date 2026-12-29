using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.UserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByUserIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.StatName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByUserIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001559")]
	[Address(RVA = "0x1B9581C", Offset = "0x1B9181C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByUserIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyLeaderboardUserScoreByUserIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
