using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009D")]
internal struct SetDisplayPreferenceOptionsInternal : ISettable<SetDisplayPreferenceOptions>, IDisposable
{
	[Token(Token = "0x40002FC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002FD")]
	[FieldOffset(Offset = "0x4")]
	private NotificationLocation m_NotificationLocation;

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1B4D954", Offset = "0x1B49954", Length = "0x14")]
	public void Set(ref SetDisplayPreferenceOptions other)
	{
		m_ApiVersion = 1;
		m_NotificationLocation = other.NotificationLocation__BackingField;
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1B4D968", Offset = "0x1B49968", Length = "0x4")]
	public void Dispose()
	{
	}
}
