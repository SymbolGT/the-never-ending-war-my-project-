using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002C1")]
internal struct UserTokenInternal : IGettable<UserToken>
{
	[Token(Token = "0x4000824")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000825")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x4000826")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Token;

	[Token(Token = "0x6000D17")]
	[Address(RVA = "0x1B7137C", Offset = "0x1B6D37C", Length = "0xC8")]
	public void Get(out UserToken other)
	{
		other = default;
	}
}
