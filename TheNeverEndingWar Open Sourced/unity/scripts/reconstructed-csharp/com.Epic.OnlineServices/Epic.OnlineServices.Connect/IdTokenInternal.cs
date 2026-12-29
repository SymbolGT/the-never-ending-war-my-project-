using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A4")]
internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
{
	[Token(Token = "0x400120B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400120C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ProductUserId;

	[Token(Token = "0x400120D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_JsonWebToken;

	[Token(Token = "0x6001BE3")]
	[Address(RVA = "0x1BB1C24", Offset = "0x1BADC24", Length = "0xC8")]
	public unsafe void Get(out IdToken other)
	{
		other.ProductUserId__BackingField = null;
		other.JsonWebToken__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		ProductUserId productUserId = default;
		other.ProductUserId__BackingField = productUserId;
		// not recovered: Method not found @1833880
		Helper.Get(m_JsonWebToken, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001BE4")]
	[Address(RVA = "0x1BB1CEC", Offset = "0x1BADCEC", Length = "0x8C")]
	public void Set(ref IdToken other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.ProductUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.JsonWebToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001BE5")]
	[Address(RVA = "0x1BB1D78", Offset = "0x1BADD78", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
