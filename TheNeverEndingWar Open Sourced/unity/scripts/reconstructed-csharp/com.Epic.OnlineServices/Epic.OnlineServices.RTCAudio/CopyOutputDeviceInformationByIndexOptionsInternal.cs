using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000226")]
internal struct CopyOutputDeviceInformationByIndexOptionsInternal : ISettable<CopyOutputDeviceInformationByIndexOptions>, IDisposable
{
	[Token(Token = "0x40006CC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006CD")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DeviceIndex;

	[Token(Token = "0x6000AC0")]
	[Address(RVA = "0x1B661EC", Offset = "0x1B621EC", Length = "0x14")]
	public void Set(ref CopyOutputDeviceInformationByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_DeviceIndex = other.DeviceIndex__BackingField;
	}

	[Token(Token = "0x6000AC1")]
	[Address(RVA = "0x1B66200", Offset = "0x1B62200", Length = "0x4")]
	public void Dispose()
	{
	}
}
