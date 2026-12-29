using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000445")]
internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>
{
	[Token(Token = "0x4000C38")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000C39")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000C3A")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Platform;

	[Token(Token = "0x4000C3B")]
	[FieldOffset(Offset = "0x14")]
	private int m_AllowsCrossplay;

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0x1B87C50", Offset = "0x1B83C50", Length = "0xC8")]
	public void Get(out LobbyDetailsMemberInfo other)
	{
		other.UserId__BackingField = null;
		other.Platform__BackingField = 0u;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		ProductUserId productUserId = default;
		other.UserId__BackingField = productUserId;
		// not recovered: Method not found @1833880
		other.Platform__BackingField = m_Platform;
		Helper.Get(m_AllowsCrossplay, out bool to);
		other.AllowsCrossplay__BackingField = to;
	}
}
