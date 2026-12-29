using System;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033F")]
internal struct PresenceModificationSetStatusOptionsInternal : ISettable<PresenceModificationSetStatusOptions>, IDisposable
{
	[Token(Token = "0x400096C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400096D")]
	[FieldOffset(Offset = "0x4")]
	private Status m_Status;

	[Token(Token = "0x6000F02")]
	[Address(RVA = "0x1B79A64", Offset = "0x1B75A64", Length = "0x14")]
	public void Set(ref PresenceModificationSetStatusOptions other)
	{
		m_ApiVersion = 1;
		m_Status = other.Status__BackingField;
	}

	[Token(Token = "0x6000F03")]
	[Address(RVA = "0x1B79F94", Offset = "0x1B75F94", Length = "0x4")]
	public void Dispose()
	{
	}
}
