using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000458")]
internal struct LobbyModificationRemoveAttributeOptionsInternal : ISettable<LobbyModificationRemoveAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000CC9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CCA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x6001369")]
	[Address(RVA = "0x1B8CFB8", Offset = "0x1B88FB8", Length = "0x7C")]
	public void Set(ref LobbyModificationRemoveAttributeOptions other)
	{
	}

	[Token(Token = "0x600136A")]
	[Address(RVA = "0x1B8D750", Offset = "0x1B89750", Length = "0x58")]
	public void Dispose()
	{
	}
}
