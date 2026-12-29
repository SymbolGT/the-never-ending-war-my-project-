using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000690")]
internal struct CreateDeviceIdOptionsInternal : ISettable<CreateDeviceIdOptions>, IDisposable
{
	[Token(Token = "0x40011D8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011D9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DeviceModel;

	[Token(Token = "0x6001BA0")]
	[Address(RVA = "0x1BB1268", Offset = "0x1BAD268", Length = "0x7C")]
	public void Set(ref CreateDeviceIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.DeviceModel__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateDeviceIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001BA1")]
	[Address(RVA = "0x1BB12E4", Offset = "0x1BAD2E4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateDeviceIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
