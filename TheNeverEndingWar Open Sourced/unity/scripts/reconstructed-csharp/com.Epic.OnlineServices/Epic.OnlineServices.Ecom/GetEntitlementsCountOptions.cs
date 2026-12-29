using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005CD")]
public struct GetEntitlementsCountOptions
{
	[Token(Token = "0x170005ED")]
	[field: Token(Token = "0x4001033")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018D2")]
		[Address(RVA = "0x1BA52D8", Offset = "0x1BA12D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018D3")]
		[Address(RVA = "0x1BA52E0", Offset = "0x1BA12E0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
