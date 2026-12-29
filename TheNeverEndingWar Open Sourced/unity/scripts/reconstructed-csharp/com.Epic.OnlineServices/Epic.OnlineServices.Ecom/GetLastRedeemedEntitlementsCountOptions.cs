using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D5")]
public struct GetLastRedeemedEntitlementsCountOptions
{
	[Token(Token = "0x170005F4")]
	[field: Token(Token = "0x4001045")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018E8")]
		[Address(RVA = "0x1BA54C0", Offset = "0x1BA14C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018E9")]
		[Address(RVA = "0x1BA54C8", Offset = "0x1BA14C8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
