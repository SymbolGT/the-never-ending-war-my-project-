using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DF")]
public struct ItemOwnership
{
	[Token(Token = "0x170005FB")]
	[field: Token(Token = "0x4001058")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Id
	{
		[Token(Token = "0x6001900")]
		[Address(RVA = "0x1BA5700", Offset = "0x1BA1700", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001901")]
		[Address(RVA = "0x1BA5708", Offset = "0x1BA1708", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005FC")]
	[field: Token(Token = "0x4001059")]
	[field: FieldOffset(Offset = "0x8")]
	public OwnershipStatus OwnershipStatus
	{
		[Token(Token = "0x6001902")]
		[Address(RVA = "0x1BA5710", Offset = "0x1BA1710", Length = "0x8")]
		get;
		[Token(Token = "0x6001903")]
		[Address(RVA = "0x1BA5718", Offset = "0x1BA1718", Length = "0x8")]
		set;
	}
}
