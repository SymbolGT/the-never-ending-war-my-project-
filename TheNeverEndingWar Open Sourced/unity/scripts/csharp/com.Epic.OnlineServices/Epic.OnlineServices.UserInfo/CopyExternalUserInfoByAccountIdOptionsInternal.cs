using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000030")]
internal struct CopyExternalUserInfoByAccountIdOptionsInternal : ISettable<CopyExternalUserInfoByAccountIdOptions>, IDisposable
{
	[Token(Token = "0x4000184")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000185")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000186")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000187")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AccountId;

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1B47F74", Offset = "0x1B43F74", Length = "0x90")]
	public void Set(ref CopyExternalUserInfoByAccountIdOptions other)
	{
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x1B48004", Offset = "0x1B44004", Length = "0x64")]
	public void Dispose()
	{
	}
}
