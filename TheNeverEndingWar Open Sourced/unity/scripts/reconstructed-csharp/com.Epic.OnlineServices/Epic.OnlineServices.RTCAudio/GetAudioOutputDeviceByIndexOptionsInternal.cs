using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200022C")]
internal struct GetAudioOutputDeviceByIndexOptionsInternal : ISettable<GetAudioOutputDeviceByIndexOptions>, IDisposable
{
	[Token(Token = "0x40006D3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006D4")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DeviceInfoIndex;

	[Token(Token = "0x6000ACA")]
	[Address(RVA = "0x1B6624C", Offset = "0x1B6224C", Length = "0x14")]
	public void Set(ref GetAudioOutputDeviceByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_DeviceInfoIndex = other.DeviceInfoIndex__BackingField;
	}

	[Token(Token = "0x6000ACB")]
	[Address(RVA = "0x1B66260", Offset = "0x1B62260", Length = "0x4")]
	public void Dispose()
	{
	}
}
