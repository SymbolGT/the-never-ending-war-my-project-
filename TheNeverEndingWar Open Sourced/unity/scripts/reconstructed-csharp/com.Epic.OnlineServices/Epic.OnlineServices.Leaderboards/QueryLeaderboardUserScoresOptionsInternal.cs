using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000513")]
internal struct QueryLeaderboardUserScoresOptionsInternal : ISettable<QueryLeaderboardUserScoresOptions>, IDisposable
{
	[Token(Token = "0x4000DEC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DED")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserIds;

	[Token(Token = "0x4000DEE")]
	[FieldOffset(Offset = "0x10")]
	private uint m_UserIdsCount;

	[Token(Token = "0x4000DEF")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_StatInfo;

	[Token(Token = "0x4000DF0")]
	[FieldOffset(Offset = "0x20")]
	private uint m_StatInfoCount;

	[Token(Token = "0x4000DF1")]
	[FieldOffset(Offset = "0x28")]
	private long m_StartTime;

	[Token(Token = "0x4000DF2")]
	[FieldOffset(Offset = "0x30")]
	private long m_EndTime;

	[Token(Token = "0x4000DF3")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60015D9")]
	[Address(RVA = "0x1B96B60", Offset = "0x1B92B60", Length = "0x120")]
	public unsafe void Set(ref QueryLeaderboardUserScoresOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((System.__Canon[])(object)other.UserIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)), out System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), false);
		Helper.Set<UserScoresQueryStatInfo, UserScoresQueryStatInfoInternal>(other.StatInfo__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), out System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)), false);
		object obj = default;
		Helper.Set((DateTimeOffset?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		object obj2 = default;
		Helper.Set((DateTimeOffset?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
	}

	[Token(Token = "0x60015DA")]
	[Address(RVA = "0x1B97D3C", Offset = "0x1B93D3C", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryLeaderboardUserScoresOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
	}
}
