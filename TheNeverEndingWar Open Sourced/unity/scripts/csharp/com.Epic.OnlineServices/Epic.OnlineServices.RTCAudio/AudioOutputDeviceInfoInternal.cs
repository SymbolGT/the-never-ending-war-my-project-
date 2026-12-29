using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000220")]
internal struct AudioOutputDeviceInfoInternal : IGettable<AudioOutputDeviceInfo>
{
	[Token(Token = "0x40006BC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40006BD")]
	[FieldOffset(Offset = "0x4")]
	private int m_DefaultDevice;

	[Token(Token = "0x40006BE")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DeviceId;

	[Token(Token = "0x40006BF")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DeviceName;

	[Token(Token = "0x6000AAD")]
	[Address(RVA = "0x1B65F98", Offset = "0x1B61F98", Length = "0xD0")]
	public void Get(out AudioOutputDeviceInfo other)
	{
		other = default;
	}
}
