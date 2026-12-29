using System;
using Cpp2ILInjected;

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
	public void Get(out SandboxIdItemOwnership other)
	{
		other = default;
	}
}
