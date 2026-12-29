using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B7")]
public struct CopyLastRedeemEntitlementsResultByIndexOptions
{
	[Token(Token = "0x170005D2")]
	[field: Token(Token = "0x4000FB5")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001867")]
		[Address(RVA = "0x1BA1A60", Offset = "0x1B9DA60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001868")]
		[Address(RVA = "0x1BA1A68", Offset = "0x1B9DA68", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005D3")]
	[field: Token(Token = "0x4000FB6")]
	[field: FieldOffset(Offset = "0x8")]
	public uint EntitlementIndex
	{
		[Token(Token = "0x6001869")]
		[Address(RVA = "0x1BA1A70", Offset = "0x1B9DA70", Length = "0x8")]
		get;
		[Token(Token = "0x600186A")]
		[Address(RVA = "0x1BA1A78", Offset = "0x1B9DA78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005D4")]
	[field: Token(Token = "0x4000FB7")]
	[field: FieldOffset(Offset = "0xC")]
	public RedeemEntitlementsResultListType ResultType
	{
		[Token(Token = "0x600186B")]
		[Address(RVA = "0x1BA1A80", Offset = "0x1B9DA80", Length = "0x8")]
		get;
		[Token(Token = "0x600186C")]
		[Address(RVA = "0x1BA1A88", Offset = "0x1B9DA88", Length = "0x8")]
		set;
	}
}
