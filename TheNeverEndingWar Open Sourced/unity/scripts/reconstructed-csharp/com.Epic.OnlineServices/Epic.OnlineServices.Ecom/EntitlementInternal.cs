using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005CA")]
internal struct EntitlementInternal : IGettable<Entitlement>
{
	[Token(Token = "0x4001027")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001028")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_EntitlementName;

	[Token(Token = "0x4001029")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EntitlementId;

	[Token(Token = "0x400102A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CatalogItemId;

	[Token(Token = "0x400102B")]
	[FieldOffset(Offset = "0x20")]
	private int m_ServerIndex;

	[Token(Token = "0x400102C")]
	[FieldOffset(Offset = "0x24")]
	private int m_Redeemed;

	[Token(Token = "0x400102D")]
	[FieldOffset(Offset = "0x28")]
	private long m_EndTimestamp;

	[Token(Token = "0x60018CB")]
	[Address(RVA = "0x1BA514C", Offset = "0x1BA114C", Length = "0x108")]
	public unsafe void Get(out Entitlement other)
	{
		other.EndTimestamp__BackingField = 0L;
		other.EntitlementName__BackingField = null;
		other.CatalogItemId__BackingField = null;
		Helper.Get(m_EntitlementName, out Utf8String to);
		other.EntitlementName__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_EntitlementId, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_CatalogItemId, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to3;
		// not recovered: Method not found @1833880
		_ = m_ServerIndex;
		Helper.Get(m_Redeemed, out bool _);
		_ = m_EndTimestamp;
	}
}
