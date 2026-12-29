using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C5")]
public struct CopyTransactionByIndexOptions
{
	[Token(Token = "0x170005E3")]
	[field: Token(Token = "0x4000FDE")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001897")]
		[Address(RVA = "0x1BA21F0", Offset = "0x1B9E1F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001898")]
		[Address(RVA = "0x1BA21F8", Offset = "0x1B9E1F8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E4")]
	[field: Token(Token = "0x4000FDF")]
	[field: FieldOffset(Offset = "0x8")]
	public uint TransactionIndex
	{
		[Token(Token = "0x6001899")]
		[Address(RVA = "0x1BA2200", Offset = "0x1B9E200", Length = "0x8")]
		get;
		[Token(Token = "0x600189A")]
		[Address(RVA = "0x1BA2208", Offset = "0x1B9E208", Length = "0x8")]
		set;
	}
}
