using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000034")]
internal struct CopyExternalUserInfoByIndexOptionsInternal : ISettable<CopyExternalUserInfoByIndexOptions>, IDisposable
{
	[Token(Token = "0x4000192")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000193")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000194")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000195")]
	[FieldOffset(Offset = "0x18")]
	private uint m_Index;

	[Token(Token = "0x6000394")]
	[Address(RVA = "0x1B481B4", Offset = "0x1B441B4", Length = "0x90")]
	public void Set(ref CopyExternalUserInfoByIndexOptions other)
	{
	}

	[Token(Token = "0x6000395")]
	[Address(RVA = "0x1B48244", Offset = "0x1B44244", Length = "0x5C")]
	public void Dispose()
	{
	}
}
