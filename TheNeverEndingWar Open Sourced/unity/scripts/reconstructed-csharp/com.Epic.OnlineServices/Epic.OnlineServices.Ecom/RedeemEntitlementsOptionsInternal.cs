using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000617")]
internal struct RedeemEntitlementsOptionsInternal : ISettable<RedeemEntitlementsOptions>, IDisposable
{
	[Token(Token = "0x40010D8")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40010D9")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010DA")]
	[FieldOffset(Offset = "0x10")]
	private uint m_EntitlementIdCount;

	[Token(Token = "0x40010DB")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_EntitlementIds;

	[Token(Token = "0x60019E2")]
	[Address(RVA = "0x1BA4FA4", Offset = "0x1BA0FA4", Length = "0x94")]
	public void Set(ref RedeemEntitlementsOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RedeemEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.EntitlementIds__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RedeemEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), out System.Runtime.CompilerServices.Unsafe.As<RedeemEntitlementsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)), true);
	}

	[Token(Token = "0x60019E3")]
	[Address(RVA = "0x1BA8490", Offset = "0x1BA4490", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RedeemEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RedeemEntitlementsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
