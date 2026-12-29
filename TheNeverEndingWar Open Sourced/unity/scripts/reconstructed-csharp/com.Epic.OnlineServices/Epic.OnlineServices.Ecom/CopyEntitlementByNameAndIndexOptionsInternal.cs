using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B0")]
internal struct CopyEntitlementByNameAndIndexOptionsInternal : ISettable<CopyEntitlementByNameAndIndexOptions>, IDisposable
{
	[Token(Token = "0x4000F9E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F9F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000FA0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementName;

	[Token(Token = "0x4000FA1")]
	[FieldOffset(Offset = "0x18")]
	private uint m_Index;

	[Token(Token = "0x600184F")]
	[Address(RVA = "0x1BA15FC", Offset = "0x1B9D5FC", Length = "0x98")]
	public void Set(ref CopyEntitlementByNameAndIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyEntitlementByNameAndIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.EntitlementName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyEntitlementByNameAndIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_Index = other.Index__BackingField;
	}

	[Token(Token = "0x6001850")]
	[Address(RVA = "0x1BA1694", Offset = "0x1B9D694", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyEntitlementByNameAndIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyEntitlementByNameAndIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
