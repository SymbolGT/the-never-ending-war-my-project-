using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out OutputDeviceInformation other)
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
