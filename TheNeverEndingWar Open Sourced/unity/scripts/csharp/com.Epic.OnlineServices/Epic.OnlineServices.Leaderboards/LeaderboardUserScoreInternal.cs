using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FD")]
internal struct LeaderboardUserScoreInternal : IGettable<LeaderboardUserScore>
{
	[Token(Token = "0x4000DB6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DB7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000DB8")]
	[FieldOffset(Offset = "0x10")]
	private int m_Score;

	[Token(Token = "0x600157A")]
	[Address(RVA = "0x1B95C54", Offset = "0x1B91C54", Length = "0xA4")]
	public void Get(out LeaderboardUserScore other)
	{
		other = default;
	}
}
