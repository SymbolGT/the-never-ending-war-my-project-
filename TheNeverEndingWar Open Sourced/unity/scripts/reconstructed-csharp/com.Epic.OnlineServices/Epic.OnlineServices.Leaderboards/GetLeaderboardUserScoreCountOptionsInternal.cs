using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F8")]
internal struct GetLeaderboardUserScoreCountOptionsInternal : ISettable<GetLeaderboardUserScoreCountOptions>, IDisposable
{
	[Token(Token = "0x4000DA4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DA5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_StatName;

	[Token(Token = "0x600156B")]
	[Address(RVA = "0x1B95A44", Offset = "0x1B91A44", Length = "0x7C")]
	public void Set(ref GetLeaderboardUserScoreCountOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.StatName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<GetLeaderboardUserScoreCountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600156C")]
	[Address(RVA = "0x1B95AC0", Offset = "0x1B91AC0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<GetLeaderboardUserScoreCountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
