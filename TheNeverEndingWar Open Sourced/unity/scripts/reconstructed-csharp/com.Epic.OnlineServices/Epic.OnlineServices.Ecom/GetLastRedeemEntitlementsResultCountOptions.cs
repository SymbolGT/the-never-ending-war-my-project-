using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D3")]
public struct GetLastRedeemEntitlementsResultCountOptions
{
	[Token(Token = "0x170005F2")]
	[field: Token(Token = "0x4001040")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018E2")]
		[Address(RVA = "0x1BA5448", Offset = "0x1BA1448", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018E3")]
		[Address(RVA = "0x1BA5450", Offset = "0x1BA1450", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005F3")]
	[field: Token(Token = "0x4001041")]
	[field: FieldOffset(Offset = "0x8")]
	public RedeemEntitlementsResultListType ResultType
	{
		[Token(Token = "0x60018E4")]
		[Address(RVA = "0x1BA5458", Offset = "0x1BA1458", Length = "0x8")]
		get;
		[Token(Token = "0x60018E5")]
		[Address(RVA = "0x1BA5460", Offset = "0x1BA1460", Length = "0x8")]
		set;
	}
}
