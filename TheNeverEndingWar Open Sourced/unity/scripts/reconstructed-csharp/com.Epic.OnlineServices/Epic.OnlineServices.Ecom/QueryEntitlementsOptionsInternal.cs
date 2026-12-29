using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000603")]
internal struct QueryEntitlementsOptionsInternal : ISettable<QueryEntitlementsOptions>, IDisposable
{
	[Token(Token = "0x4001089")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400108A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400108B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementNames;

	[Token(Token = "0x400108C")]
	[FieldOffset(Offset = "0x18")]
	private uint m_EntitlementNameCount;

	[Token(Token = "0x400108D")]
	[FieldOffset(Offset = "0x1C")]
	private int m_IncludeRedeemed;

	[Token(Token = "0x400108E")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_OverrideCatalogNamespace;

	[Token(Token = "0x6001982")]
	[Address(RVA = "0x1BA4178", Offset = "0x1BA0178", Length = "0xB4")]
	public void Set(ref QueryEntitlementsOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.EntitlementNames__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), out System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), true);
		Helper.Set(other.IncludeRedeemed__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 28)));
		Helper.Set(other.OverrideCatalogNamespace__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}

	[Token(Token = "0x6001983")]
	[Address(RVA = "0x1BA7AA0", Offset = "0x1BA3AA0", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
	}
}
