using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000320")]
internal struct HasExplicitPresenceOptionsInternal : ISettable<HasExplicitPresenceOptions>, IDisposable
{
	[Token(Token = "0x400090F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000910")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x6000E83")]
	[Address(RVA = "0x1B7730C", Offset = "0x1B7330C", Length = "0x7C")]
	public void Set(ref HasExplicitPresenceOptions other)
	{
	}

	[Token(Token = "0x6000E84")]
	[Address(RVA = "0x1B77388", Offset = "0x1B73388", Length = "0x58")]
	public void Dispose()
	{
	}
}
