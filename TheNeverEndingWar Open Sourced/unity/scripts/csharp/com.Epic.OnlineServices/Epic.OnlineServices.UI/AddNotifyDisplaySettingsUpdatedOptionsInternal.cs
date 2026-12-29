using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000058")]
internal struct AddNotifyDisplaySettingsUpdatedOptionsInternal : ISettable<AddNotifyDisplaySettingsUpdatedOptions>, IDisposable
{
	[Token(Token = "0x40001FD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x1B4A7F4", Offset = "0x1B467F4", Length = "0xC")]
	public void Set(ref AddNotifyDisplaySettingsUpdatedOptions other)
	{
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x1B4A800", Offset = "0x1B46800", Length = "0x4")]
	public void Dispose()
	{
	}
}
