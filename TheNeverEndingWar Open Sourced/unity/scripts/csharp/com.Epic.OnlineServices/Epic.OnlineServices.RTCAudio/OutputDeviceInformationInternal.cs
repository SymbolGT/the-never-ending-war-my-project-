using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000275")]
internal struct OutputDeviceInformationInternal : IGettable<OutputDeviceInformation>
{
	[Token(Token = "0x4000713")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000714")]
	[FieldOffset(Offset = "0x4")]
	private int m_DefaultDevice;

	[Token(Token = "0x4000715")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x4000716")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceName;

	[Token(Token = "0x6000BC1")]
	[Address(RVA = "0x1B6B6D8", Offset = "0x1B676D8", Length = "0xD0")]
	public void Get(out OutputDeviceInformation other)
	{
		other = default;
	}
}
