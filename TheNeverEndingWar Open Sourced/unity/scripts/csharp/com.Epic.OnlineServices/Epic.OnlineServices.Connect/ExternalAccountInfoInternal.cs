using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069C")]
internal struct ExternalAccountInfoInternal : IGettable<ExternalAccountInfo>
{
	[Token(Token = "0x40011F2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011F3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x40011F4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40011F5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x40011F6")]
	[FieldOffset(Offset = "0x20")]
	private ExternalAccountType m_AccountIdType;

	[Token(Token = "0x40011F7")]
	[FieldOffset(Offset = "0x28")]
	private long m_LastLoginTime;

	[Token(Token = "0x6001BCA")]
	[Address(RVA = "0x1BB17AC", Offset = "0x1BAD7AC", Length = "0x124")]
	public void Get(out ExternalAccountInfo other)
	{
		other = default;
	}
}
