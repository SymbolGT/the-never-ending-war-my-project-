using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021C")]
internal struct AudioInputDeviceInfoInternal : IGettable<AudioInputDeviceInfo>
{
	[Token(Token = "0x40006AD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006AE")]
	[FieldOffset(Offset = "0x4")]
	private int m_DefaultDevice;

	[Token(Token = "0x40006AF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x40006B0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceName;

	[Token(Token = "0x6000A9A")]
	[Address(RVA = "0x1B65D4C", Offset = "0x1B61D4C", Length = "0xD0")]
	public void Get(out AudioInputDeviceInfo other)
	{
		other = default;
	}
}
