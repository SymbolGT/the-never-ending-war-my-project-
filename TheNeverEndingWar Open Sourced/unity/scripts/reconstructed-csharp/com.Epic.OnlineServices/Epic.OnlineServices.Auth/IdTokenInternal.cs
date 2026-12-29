using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CF")]
internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
{
	[Token(Token = "0x40015C5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015C6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AccountId;

	[Token(Token = "0x40015C7")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_JsonWebToken;

	[Token(Token = "0x600207F")]
	[Address(RVA = "0x1BC464C", Offset = "0x1BC064C", Length = "0xC8")]
	public unsafe void Get(out IdToken other)
	{
		other.AccountId__BackingField = null;
		other.JsonWebToken__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		EpicAccountId epicAccountId = default;
		other.AccountId__BackingField = epicAccountId;
		// not recovered: Method not found @1833880
		Helper.Get(m_JsonWebToken, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6002080")]
	[Address(RVA = "0x1BC4714", Offset = "0x1BC0714", Length = "0x8C")]
	public void Set(ref IdToken other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.AccountId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.JsonWebToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6002081")]
	[Address(RVA = "0x1BC47A0", Offset = "0x1BC07A0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<IdTokenInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
