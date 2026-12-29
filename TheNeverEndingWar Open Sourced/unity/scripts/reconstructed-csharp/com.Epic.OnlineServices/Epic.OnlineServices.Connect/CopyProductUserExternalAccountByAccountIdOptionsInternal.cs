using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000686")]
internal struct CopyProductUserExternalAccountByAccountIdOptionsInternal : ISettable<CopyProductUserExternalAccountByAccountIdOptions>, IDisposable
{
	[Token(Token = "0x40011C3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40011C4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40011C5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AccountId;

	[Token(Token = "0x6001B84")]
	[Address(RVA = "0x1BB0DA4", Offset = "0x1BACDA4", Length = "0x8C")]
	public void Set(ref CopyProductUserExternalAccountByAccountIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.TargetUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.AccountId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x6001B85")]
	[Address(RVA = "0x1BB0E30", Offset = "0x1BACE30", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyProductUserExternalAccountByAccountIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
