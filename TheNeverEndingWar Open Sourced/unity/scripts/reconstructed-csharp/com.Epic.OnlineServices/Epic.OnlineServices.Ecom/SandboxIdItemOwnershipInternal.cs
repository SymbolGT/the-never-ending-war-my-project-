using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200061A")]
internal struct SandboxIdItemOwnershipInternal : IGettable<SandboxIdItemOwnership>
{
	[Token(Token = "0x40010E2")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_SandboxId;

	[Token(Token = "0x40010E3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_OwnedCatalogItemIds;

	[Token(Token = "0x40010E4")]
	[FieldOffset(Offset = "0x10")]
	private uint m_OwnedCatalogItemIdsCount;

	[Token(Token = "0x60019E8")]
	[Address(RVA = "0x1BA8514", Offset = "0x1BA4514", Length = "0xBC")]
	public unsafe void Get(out SandboxIdItemOwnership other)
	{
		other.SandboxId__BackingField = null;
		other.OwnedCatalogItemIds__BackingField = null;
		Helper.Get(m_SandboxId, out Utf8String to);
		other.SandboxId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_OwnedCatalogItemIds, out var to2, m_OwnedCatalogItemIdsCount, isArrayItemAllocated: true);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
