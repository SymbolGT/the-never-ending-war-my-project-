using System;
using Cpp2ILInjected;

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
	public void Set(ref QueryLeaderboardUserScoresOptions other)
	{
	}

	[Token(Token = "0x60015DA")]
	[Address(RVA = "0x1B97D3C", Offset = "0x1B93D3C", Length = "0x70")]
	public void Dispose()
	{
	}
}
