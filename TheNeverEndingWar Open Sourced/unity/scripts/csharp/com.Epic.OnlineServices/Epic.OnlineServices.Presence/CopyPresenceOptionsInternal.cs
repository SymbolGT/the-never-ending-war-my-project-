using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000318")]
internal struct CopyPresenceOptionsInternal : ISettable<CopyPresenceOptions>, IDisposable
{
	[Token(Token = "0x40008FE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40008FF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000900")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0x1B76E54", Offset = "0x1B72E54", Length = "0x8C")]
	public void Set(ref CopyPresenceOptions other)
	{
	}

	[Token(Token = "0x6000E6F")]
	[Address(RVA = "0x1B76EE0", Offset = "0x1B72EE0", Length = "0x64")]
	public void Dispose()
	{
	}
}
