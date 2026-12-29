using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002A")]
internal struct BestDisplayNameInternal : IGettable<BestDisplayName>
{
	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DisplayNameSanitized;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Nickname;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0x28")]
	private uint m_PlatformType;

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x1B47C18", Offset = "0x1B43C18", Length = "0x110")]
	public void Get(out BestDisplayName other)
	{
		other = default;
	}
}
