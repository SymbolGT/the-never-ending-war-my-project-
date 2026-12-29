using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005AD")]
public struct CopyEntitlementByIndexOptions
{
	[Token(Token = "0x170005C5")]
	[field: Token(Token = "0x4000F96")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001843")]
		[Address(RVA = "0x1BA14CC", Offset = "0x1B9D4CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001844")]
		[Address(RVA = "0x1BA14D4", Offset = "0x1B9D4D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C6")]
	[field: Token(Token = "0x4000F97")]
	[field: FieldOffset(Offset = "0x8")]
	public uint EntitlementIndex
	{
		[Token(Token = "0x6001845")]
		[Address(RVA = "0x1BA14DC", Offset = "0x1B9D4DC", Length = "0x8")]
		get;
		[Token(Token = "0x6001846")]
		[Address(RVA = "0x1BA14E4", Offset = "0x1B9D4E4", Length = "0x8")]
		set;
	}
}
