using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000460")]
internal struct LobbyModificationSetInvitesAllowedOptionsInternal : ISettable<LobbyModificationSetInvitesAllowedOptions>, IDisposable
{
	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0x4")]
	private int m_InvitesAllowed;

	[Token(Token = "0x6001379")]
	[Address(RVA = "0x1B8D438", Offset = "0x1B89438", Length = "0x78")]
	public void Set(ref LobbyModificationSetInvitesAllowedOptions other)
	{
		m_ApiVersion = 1;
		bool flag = !other.InvitesAllowed__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<LobbyModificationSetInvitesAllowedOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
	}

	[Token(Token = "0x600137A")]
	[Address(RVA = "0x1B8D8F0", Offset = "0x1B898F0", Length = "0x4")]
	public void Dispose()
	{
	}
}
