using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200003A")]
internal struct GetExternalUserInfoCountOptionsInternal : ISettable<GetExternalUserInfoCountOptions>, IDisposable
{
	[Token(Token = "0x40001A6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40001A7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40001A8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x1B484D4", Offset = "0x1B444D4", Length = "0x84")]
	public void Set(ref GetExternalUserInfoCountOptions other)
	{
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x1B48558", Offset = "0x1B44558", Length = "0x5C")]
	public void Dispose()
	{
	}
}
