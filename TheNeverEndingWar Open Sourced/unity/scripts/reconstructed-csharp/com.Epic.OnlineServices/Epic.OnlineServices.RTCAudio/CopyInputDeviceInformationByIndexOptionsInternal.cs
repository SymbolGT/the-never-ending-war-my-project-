using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000224")]
internal struct CopyInputDeviceInformationByIndexOptionsInternal : ISettable<CopyInputDeviceInformationByIndexOptions>, IDisposable
{
	[Token(Token = "0x40006C9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006CA")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DeviceIndex;

	[Token(Token = "0x6000ABC")]
	[Address(RVA = "0x1B661C4", Offset = "0x1B621C4", Length = "0x14")]
	public void Set(ref CopyInputDeviceInformationByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_DeviceIndex = other.DeviceIndex__BackingField;
	}

	[Token(Token = "0x6000ABD")]
	[Address(RVA = "0x1B661D8", Offset = "0x1B621D8", Length = "0x4")]
	public void Dispose()
	{
	}
}
