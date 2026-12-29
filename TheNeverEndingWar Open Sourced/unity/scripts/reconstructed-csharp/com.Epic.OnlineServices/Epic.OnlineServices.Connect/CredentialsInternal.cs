using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000696")]
internal struct CredentialsInternal : ISettable<Credentials>, IDisposable
{
	[Token(Token = "0x40011E5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011E6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Token;

	[Token(Token = "0x40011E7")]
	[FieldOffset(Offset = "0x10")]
	private ExternalCredentialType m_Type;

	[Token(Token = "0x6001BB4")]
	[Address(RVA = "0x1BB1574", Offset = "0x1BAD574", Length = "0x88")]
	public void Set(ref Credentials other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Token__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Type = other.Type__BackingField;
	}

	[Token(Token = "0x6001BB5")]
	[Address(RVA = "0x1BB15FC", Offset = "0x1BAD5FC", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CredentialsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
