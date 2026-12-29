using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x200080B")]
internal struct VerifyUserAuthOptionsInternal : ISettable<VerifyUserAuthOptions>, IDisposable
{
	[Token(Token = "0x4001665")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001666")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AuthToken;

	[Token(Token = "0x6002184")]
	[Address(RVA = "0x1BC84B8", Offset = "0x1BC44B8", Length = "0xB8")]
	public unsafe void Set(ref VerifyUserAuthOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		// not recovered: Method not found @3AE3D60
		// not recovered: Method not found @3AE3D60
		object obj = default;
		Helper.Set<Token, TokenInternal>((Token?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<VerifyUserAuthOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6002185")]
	[Address(RVA = "0x1BC8570", Offset = "0x1BC4570", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<VerifyUserAuthOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
