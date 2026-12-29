using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A6")]
public struct CheckoutEntry
{
	[Token(Token = "0x170005BE")]
	[field: Token(Token = "0x4000F80")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String OfferId
	{
		[Token(Token = "0x600182F")]
		[Address(RVA = "0x1BA1164", Offset = "0x1B9D164", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001830")]
		[Address(RVA = "0x1BA116C", Offset = "0x1B9D16C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
