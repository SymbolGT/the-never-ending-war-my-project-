using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A0")]
internal struct ClientCredentialsInternal : ISettable<ClientCredentials>, IDisposable
{
	[Token(Token = "0x4001504")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientId;

	[Token(Token = "0x4001505")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientSecret;

	[Token(Token = "0x6001FC0")]
	[Address(RVA = "0x1BC1C6C", Offset = "0x1BBDC6C", Length = "0x84")]
	public void Set(ref ClientCredentials other)
	{
		Dispose();
		Helper.Set(other.ClientId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ClientCredentialsInternal, IntPtr>(ref this));
		Helper.Set(other.ClientSecret__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ClientCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6001FC1")]
	[Address(RVA = "0x1BC1CF0", Offset = "0x1BBDCF0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ClientCredentialsInternal, IntPtr>(ref this));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ClientCredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
