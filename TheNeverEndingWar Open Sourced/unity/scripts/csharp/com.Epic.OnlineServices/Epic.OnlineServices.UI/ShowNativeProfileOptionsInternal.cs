using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000AB")]
internal struct ShowNativeProfileOptionsInternal : ISettable<ShowNativeProfileOptions>, IDisposable
{
	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x1B4DE48", Offset = "0x1B49E48", Length = "0x84")]
	public void Set(ref ShowNativeProfileOptions other)
	{
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x1B4DECC", Offset = "0x1B49ECC", Length = "0x5C")]
	public void Dispose()
	{
	}
}
