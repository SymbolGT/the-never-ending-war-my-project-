using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000053")]
internal struct UserInfoDataInternal : IGettable<UserInfoData>
{
	[Token(Token = "0x40001E2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001E3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40001E4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Country;

	[Token(Token = "0x40001E5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40001E6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_PreferredLanguage;

	[Token(Token = "0x40001E7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Nickname;

	[Token(Token = "0x40001E8")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DisplayNameSanitized;

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x1B49B70", Offset = "0x1B45B70", Length = "0x144")]
	public void Get(out UserInfoData other)
	{
		other = default;
	}
}
