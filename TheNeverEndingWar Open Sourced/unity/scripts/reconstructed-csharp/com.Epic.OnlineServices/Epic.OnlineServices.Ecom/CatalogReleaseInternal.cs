using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A3")]
internal struct CatalogReleaseInternal : IGettable<CatalogRelease>
{
	[Token(Token = "0x4000F6C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000F6D")]
	[FieldOffset(Offset = "0x4")]
	private uint m_CompatibleAppIdCount;

	[Token(Token = "0x4000F6E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_CompatibleAppIds;

	[Token(Token = "0x4000F6F")]
	[FieldOffset(Offset = "0x10")]
	private uint m_CompatiblePlatformCount;

	[Token(Token = "0x4000F70")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_CompatiblePlatforms;

	[Token(Token = "0x4000F71")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReleaseNote;

	[Token(Token = "0x600181C")]
	[Address(RVA = "0x1BA0E74", Offset = "0x1B9CE74", Length = "0xEC")]
	public unsafe void Get(out CatalogRelease other)
	{
		other.CompatiblePlatforms__BackingField = null;
		other.ReleaseNote__BackingField = null;
		other.CompatibleAppIds__BackingField = null;
		Helper.Get(m_CompatibleAppIds, out var to, m_CompatibleAppIdCount, isArrayItemAllocated: true);
		other.CompatibleAppIds__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_CompatiblePlatforms, out var to2, m_CompatiblePlatformCount, isArrayItemAllocated: true);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_ReleaseNote, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to3;
		// not recovered: Method not found @1833880
	}
}
