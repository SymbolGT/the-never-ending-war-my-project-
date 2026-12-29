using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000187")]
internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>
{
	[Token(Token = "0x40004EC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40004ED")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionId;

	[Token(Token = "0x40004EE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_HostAddress;

	[Token(Token = "0x40004EF")]
	[FieldOffset(Offset = "0x18")]
	private uint m_NumOpenPublicConnections;

	[Token(Token = "0x40004F0")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Settings;

	[Token(Token = "0x40004F1")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_OwnerUserId;

	[Token(Token = "0x40004F2")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_OwnerServerClientId;

	[Token(Token = "0x6000849")]
	[Address(RVA = "0x1B5BBD0", Offset = "0x1B57BD0", Length = "0x168")]
	public void Get(out SessionDetailsInfo other)
	{
		other = default;
	}
}
