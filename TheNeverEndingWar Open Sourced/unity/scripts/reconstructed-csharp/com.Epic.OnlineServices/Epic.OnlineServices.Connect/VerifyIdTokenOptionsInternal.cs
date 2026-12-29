using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EF")]
internal struct VerifyIdTokenOptionsInternal : ISettable<VerifyIdTokenOptions>, IDisposable
{
	[Token(Token = "0x4001294")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001295")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_IdToken;

	[Token(Token = "0x6001D0C")]
	[Address(RVA = "0x1BB6F04", Offset = "0x1BB2F04", Length = "0xB8")]
	public unsafe void Set(ref VerifyIdTokenOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		object obj = default;
		Helper.Set<IdToken, IdTokenInternal>((IdToken?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<VerifyIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001D0D")]
	[Address(RVA = "0x1BB6FBC", Offset = "0x1BB2FBC", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<VerifyIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
