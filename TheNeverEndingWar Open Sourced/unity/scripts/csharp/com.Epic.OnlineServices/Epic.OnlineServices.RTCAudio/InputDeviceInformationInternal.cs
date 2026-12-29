using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000234")]
internal struct InputDeviceInformationInternal : IGettable<InputDeviceInformation>
{
	[Token(Token = "0x40006DB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006DC")]
	[FieldOffset(Offset = "0x4")]
	private int m_DefaultDevice;

	[Token(Token = "0x40006DD")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x40006DE")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceName;

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x1B662C4", Offset = "0x1B622C4", Length = "0xD0")]
	public void Get(out InputDeviceInformation other)
	{
		other = default;
	}
}
