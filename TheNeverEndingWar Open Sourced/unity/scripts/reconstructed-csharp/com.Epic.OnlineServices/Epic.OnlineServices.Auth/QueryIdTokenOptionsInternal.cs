using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000801")]
internal struct QueryIdTokenOptionsInternal : ISettable<QueryIdTokenOptions>, IDisposable
{
	[Token(Token = "0x400162B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400162C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400162D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetAccountId;

	[Token(Token = "0x600213F")]
	[Address(RVA = "0x1BC7AAC", Offset = "0x1BC3AAC", Length = "0x8C")]
	public void Set(ref QueryIdTokenOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.TargetAccountId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6002140")]
	[Address(RVA = "0x1BC7B38", Offset = "0x1BC3B38", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryIdTokenOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
