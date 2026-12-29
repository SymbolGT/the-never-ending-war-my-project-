using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000431")]
internal struct LobbyDetailsCopyInfoOptionsInternal : ISettable<LobbyDetailsCopyInfoOptions>, IDisposable
{
	[Token(Token = "0x4000C02")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600129F")]
	[Address(RVA = "0x1B86EB0", Offset = "0x1B82EB0", Length = "0xC")]
	public void Set(ref LobbyDetailsCopyInfoOptions other)
	{
	}

	[Token(Token = "0x60012A0")]
	[Address(RVA = "0x1B8776C", Offset = "0x1B8376C", Length = "0x4")]
	public void Dispose()
	{
	}
}
