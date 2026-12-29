using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000351")]
internal struct SetPresenceOptionsInternal : ISettable<SetPresenceOptions>, IDisposable
{
	[Token(Token = "0x4000997")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000998")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000999")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PresenceModificationHandle;

	[Token(Token = "0x6000F44")]
	[Address(RVA = "0x1B79330", Offset = "0x1B75330", Length = "0x8C")]
	public void Set(ref SetPresenceOptions other)
	{
	}

	[Token(Token = "0x6000F45")]
	[Address(RVA = "0x1B7AA64", Offset = "0x1B76A64", Length = "0x64")]
	public void Dispose()
	{
	}
}
