using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FB")]
internal struct LeaderboardRecordInternal : IGettable<LeaderboardRecord>
{
	[Token(Token = "0x4000DAF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DB0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000DB1")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Rank;

	[Token(Token = "0x4000DB2")]
	[FieldOffset(Offset = "0x14")]
	private int m_Score;

	[Token(Token = "0x4000DB3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_UserDisplayName;

	[Token(Token = "0x6001575")]
	[Address(RVA = "0x1B95B58", Offset = "0x1B91B58", Length = "0xDC")]
	public void Get(out LeaderboardRecord other)
	{
		other = default;
	}
}
