using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000228")]
internal struct GetAudioInputDeviceByIndexOptionsInternal : ISettable<GetAudioInputDeviceByIndexOptions>, IDisposable
{
	[Token(Token = "0x40006CF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006D0")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DeviceInfoIndex;

	[Token(Token = "0x6000AC4")]
	[Address(RVA = "0x1B66214", Offset = "0x1B62214", Length = "0x14")]
	public void Set(ref GetAudioInputDeviceByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_DeviceInfoIndex = other.DeviceInfoIndex__BackingField;
	}

	[Token(Token = "0x6000AC5")]
	[Address(RVA = "0x1B66228", Offset = "0x1B62228", Length = "0x4")]
	public void Dispose()
	{
	}
}
