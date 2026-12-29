using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002E")]
internal struct CopyBestDisplayNameWithPlatformOptionsInternal : ISettable<CopyBestDisplayNameWithPlatformOptions>, IDisposable
{
	[Token(Token = "0x400017D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400017E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400017F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000180")]
	[FieldOffset(Offset = "0x18")]
	private uint m_TargetPlatformType;

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x1B47E58", Offset = "0x1B43E58", Length = "0x90")]
	public void Set(ref CopyBestDisplayNameWithPlatformOptions other)
	{
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x1B47EE8", Offset = "0x1B43EE8", Length = "0x5C")]
	public void Dispose()
	{
	}
}
