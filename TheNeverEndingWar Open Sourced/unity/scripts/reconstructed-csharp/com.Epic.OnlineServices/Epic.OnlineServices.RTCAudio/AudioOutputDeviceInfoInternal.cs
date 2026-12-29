using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out AudioOutputDeviceInfo other)
	{
		other.DeviceId__BackingField = null;
		other.DeviceName__BackingField = null;
		other.DefaultDevice__BackingField = false;
		Helper.Get(m_DefaultDevice, out bool to);
		other.DefaultDevice__BackingField = to;
		Helper.Get(m_DeviceId, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_DeviceName, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to3;
		// not recovered: Method not found @1833880
	}
}
