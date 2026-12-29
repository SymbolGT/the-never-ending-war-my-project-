using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B9")]
public struct CopyLastRedeemedEntitlementByIndexOptions
{
	[Token(Token = "0x170005D5")]
	[field: Token(Token = "0x4000FBC")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600186F")]
		[Address(RVA = "0x1BA1B78", Offset = "0x1B9DB78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001870")]
		[Address(RVA = "0x1BA1B80", Offset = "0x1B9DB80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005D6")]
	[field: Token(Token = "0x4000FBD")]
	[field: FieldOffset(Offset = "0x8")]
	public uint RedeemedEntitlementIndex
	{
		[Token(Token = "0x6001871")]
		[Address(RVA = "0x1BA1B88", Offset = "0x1B9DB88", Length = "0x8")]
		get;
		[Token(Token = "0x6001872")]
		[Address(RVA = "0x1BA1B90", Offset = "0x1B9DB90", Length = "0x8")]
		set;
	}
}
