using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E0")]
internal struct ItemOwnershipInternal : IGettable<ItemOwnership>
{
	[Token(Token = "0x400105A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400105B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Id;

	[Token(Token = "0x400105C")]
	[FieldOffset(Offset = "0x10")]
	private OwnershipStatus m_OwnershipStatus;

	[Token(Token = "0x6001904")]
	[Address(RVA = "0x1BA5720", Offset = "0x1BA1720", Length = "0x90")]
	public void Get(out ItemOwnership other)
	{
		other.Id__BackingField = null;
		other.OwnershipStatus__BackingField = OwnershipStatus.NotOwned;
		Helper.Get(m_Id, out Utf8String to);
		other.Id__BackingField = to;
		// not recovered: Method not found @1833880
		other.OwnershipStatus__BackingField = m_OwnershipStatus;
	}
}
