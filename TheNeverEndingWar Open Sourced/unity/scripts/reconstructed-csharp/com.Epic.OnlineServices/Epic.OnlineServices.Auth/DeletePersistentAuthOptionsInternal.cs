using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007CD")]
internal struct DeletePersistentAuthOptionsInternal : ISettable<DeletePersistentAuthOptions>, IDisposable
{
	[Token(Token = "0x40015C1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40015C2")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_RefreshToken;

	[Token(Token = "0x6002079")]
	[Address(RVA = "0x1BC3270", Offset = "0x1BBF270", Length = "0x7C")]
	public void Set(ref DeletePersistentAuthOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.RefreshToken__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<DeletePersistentAuthOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x600207A")]
	[Address(RVA = "0x1BC45D4", Offset = "0x1BC05D4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<DeletePersistentAuthOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
