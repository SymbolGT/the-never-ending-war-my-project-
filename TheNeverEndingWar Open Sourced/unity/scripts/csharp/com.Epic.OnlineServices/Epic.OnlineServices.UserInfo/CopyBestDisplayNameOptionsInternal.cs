using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002C")]
internal struct CopyBestDisplayNameOptionsInternal : ISettable<CopyBestDisplayNameOptions>, IDisposable
{
	[Token(Token = "0x4000177")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000178")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000179")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x1B47D48", Offset = "0x1B43D48", Length = "0x84")]
	public void Set(ref CopyBestDisplayNameOptions other)
	{
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x1B47DCC", Offset = "0x1B43DCC", Length = "0x5C")]
	public void Dispose()
	{
	}
}
