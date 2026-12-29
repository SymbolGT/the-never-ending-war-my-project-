using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out InputDeviceInformation other)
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
