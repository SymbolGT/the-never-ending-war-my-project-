using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050F")]
internal struct QueryLeaderboardDefinitionsOptionsInternal : ISettable<QueryLeaderboardDefinitionsOptions>, IDisposable
{
	[Token(Token = "0x4000DDE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DDF")]
	[FieldOffset(Offset = "0x8")]
	private long m_StartTime;

	[Token(Token = "0x4000DE0")]
	[FieldOffset(Offset = "0x10")]
	private long m_EndTime;

	[Token(Token = "0x4000DE1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60015C7")]
	[Address(RVA = "0x1B96590", Offset = "0x1B92590", Length = "0xD4")]
	public unsafe void Set(ref QueryLeaderboardDefinitionsOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		object obj = default;
		Helper.Set((DateTimeOffset?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardDefinitionsOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj2 = default;
		Helper.Set((DateTimeOffset?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardDefinitionsOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x60015C8")]
	[Address(RVA = "0x1B97BE0", Offset = "0x1B93BE0", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
