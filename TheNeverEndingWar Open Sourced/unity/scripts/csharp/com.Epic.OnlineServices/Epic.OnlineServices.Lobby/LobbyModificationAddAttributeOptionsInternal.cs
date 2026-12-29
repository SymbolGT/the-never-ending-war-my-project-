using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000454")]
internal struct LobbyModificationAddAttributeOptionsInternal : ISettable<LobbyModificationAddAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000CC0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CC1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Attribute;

	[Token(Token = "0x4000CC2")]
	[FieldOffset(Offset = "0x10")]
	private LobbyAttributeVisibility m_Visibility;

	[Token(Token = "0x600135F")]
	[Address(RVA = "0x1B8CCE4", Offset = "0x1B88CE4", Length = "0xC0")]
	public void Set(ref LobbyModificationAddAttributeOptions other)
	{
	}

	[Token(Token = "0x6001360")]
	[Address(RVA = "0x1B8D650", Offset = "0x1B89650", Length = "0x58")]
	public void Dispose()
	{
	}
}
