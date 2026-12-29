using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000456")]
internal struct LobbyModificationAddMemberAttributeOptionsInternal : ISettable<LobbyModificationAddMemberAttributeOptions>, IDisposable
{
	[Token(Token = "0x4000CC5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CC6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Attribute;

	[Token(Token = "0x4000CC7")]
	[FieldOffset(Offset = "0x10")]
	private LobbyAttributeVisibility m_Visibility;

	[Token(Token = "0x6001365")]
	[Address(RVA = "0x1B8CE44", Offset = "0x1B88E44", Length = "0xC0")]
	public void Set(ref LobbyModificationAddMemberAttributeOptions other)
	{
	}

	[Token(Token = "0x6001366")]
	[Address(RVA = "0x1B8D6E8", Offset = "0x1B896E8", Length = "0x58")]
	public void Dispose()
	{
	}
}
