using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000322")]
internal struct HasPresenceOptionsInternal : ISettable<HasPresenceOptions>, IDisposable
{
	[Token(Token = "0x4000913")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000914")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000915")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x6000E89")]
	[Address(RVA = "0x1B77400", Offset = "0x1B73400", Length = "0x8C")]
	public void Set(ref HasPresenceOptions other)
	{
	}

	[Token(Token = "0x6000E8A")]
	[Address(RVA = "0x1B7748C", Offset = "0x1B7348C", Length = "0x64")]
	public void Dispose()
	{
	}
}
