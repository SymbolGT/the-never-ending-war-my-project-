using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000433")]
internal struct LobbyDetailsCopyMemberAttributeByIndexOptionsInternal : ISettable<LobbyDetailsCopyMemberAttributeByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000C05")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C06")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000C07")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AttrIndex;

	[Token(Token = "0x60012A5")]
	[Address(RVA = "0x1B86FA4", Offset = "0x1B82FA4", Length = "0x88")]
	public void Set(ref LobbyDetailsCopyMemberAttributeByIndexOptions other)
	{
	}

	[Token(Token = "0x60012A6")]
	[Address(RVA = "0x1B87790", Offset = "0x1B83790", Length = "0x58")]
	public void Dispose()
	{
	}
}
