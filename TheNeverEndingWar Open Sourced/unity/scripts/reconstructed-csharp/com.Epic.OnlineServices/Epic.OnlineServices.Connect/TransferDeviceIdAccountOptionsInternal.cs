using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E5")]
internal struct TransferDeviceIdAccountOptionsInternal : ISettable<TransferDeviceIdAccountOptions>, IDisposable
{
	[Token(Token = "0x4001269")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400126A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PrimaryLocalUserId;

	[Token(Token = "0x400126B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalDeviceUserId;

	[Token(Token = "0x400126C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ProductUserIdToPreserve;

	[Token(Token = "0x6001CD8")]
	[Address(RVA = "0x1BB67B4", Offset = "0x1BB27B4", Length = "0x9C")]
	public void Set(ref TransferDeviceIdAccountOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.PrimaryLocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.LocalDeviceUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set((Handle)other.ProductUserIdToPreserve__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}

	[Token(Token = "0x6001CD9")]
	[Address(RVA = "0x1BB6850", Offset = "0x1BB2850", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<TransferDeviceIdAccountOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
