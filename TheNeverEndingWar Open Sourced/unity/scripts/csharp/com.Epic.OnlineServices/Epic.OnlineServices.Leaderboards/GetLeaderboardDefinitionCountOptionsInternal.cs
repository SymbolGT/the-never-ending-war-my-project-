using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F4")]
internal struct GetLeaderboardDefinitionCountOptionsInternal : ISettable<GetLeaderboardDefinitionCountOptions>, IDisposable
{
	[Token(Token = "0x4000DA1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001565")]
	[Address(RVA = "0x1B95A14", Offset = "0x1B91A14", Length = "0xC")]
	public void Set(ref GetLeaderboardDefinitionCountOptions other)
	{
	}

	[Token(Token = "0x6001566")]
	[Address(RVA = "0x1B95A20", Offset = "0x1B91A20", Length = "0x4")]
	public void Dispose()
	{
	}
}
