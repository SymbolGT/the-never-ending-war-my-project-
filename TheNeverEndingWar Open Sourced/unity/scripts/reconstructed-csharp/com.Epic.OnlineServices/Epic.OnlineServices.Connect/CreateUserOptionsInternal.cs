using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000694")]
internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
{
	[Token(Token = "0x40011E1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011E2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ContinuanceToken;

	[Token(Token = "0x6001BAE")]
	[Address(RVA = "0x1BB1480", Offset = "0x1BAD480", Length = "0x7C")]
	public void Set(ref CreateUserOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.ContinuanceToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CreateUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001BAF")]
	[Address(RVA = "0x1BB14FC", Offset = "0x1BAD4FC", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CreateUserOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
