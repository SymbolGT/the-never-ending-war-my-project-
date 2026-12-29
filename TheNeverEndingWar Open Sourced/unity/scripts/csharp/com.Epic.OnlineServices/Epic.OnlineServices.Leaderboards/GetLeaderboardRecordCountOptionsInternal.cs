using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F6")]
internal struct GetLeaderboardRecordCountOptionsInternal : ISettable<GetLeaderboardRecordCountOptions>, IDisposable
{
	[Token(Token = "0x4000DA2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001567")]
	[Address(RVA = "0x1B95A24", Offset = "0x1B91A24", Length = "0xC")]
	public void Set(ref GetLeaderboardRecordCountOptions other)
	{
	}

	[Token(Token = "0x6001568")]
	[Address(RVA = "0x1B95A30", Offset = "0x1B91A30", Length = "0x4")]
	public void Dispose()
	{
	}
}
