using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000807")]
internal struct VerifyIdTokenOptionsInternal : ISettable<VerifyIdTokenOptions>, IDisposable
{
	[Token(Token = "0x400165E")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400165F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_IdToken;

	[Token(Token = "0x6002178")]
	[Address(RVA = "0x1BC8298", Offset = "0x1BC4298", Length = "0xB8")]
	public unsafe void Set(ref VerifyIdTokenOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		object obj = default;
		Helper.Set<IdToken, IdTokenInternal>((IdToken?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<VerifyIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6002179")]
	[Address(RVA = "0x1BC8350", Offset = "0x1BC4350", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<VerifyIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
