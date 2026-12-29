using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D7")]
public struct GetOfferCountOptions
{
	[Token(Token = "0x170005F5")]
	[field: Token(Token = "0x4001048")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018EC")]
		[Address(RVA = "0x1BA5528", Offset = "0x1BA1528", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018ED")]
		[Address(RVA = "0x1BA5530", Offset = "0x1BA1530", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
