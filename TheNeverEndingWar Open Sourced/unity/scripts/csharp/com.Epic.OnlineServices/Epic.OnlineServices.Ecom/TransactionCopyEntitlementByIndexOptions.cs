using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200061C")]
public struct TransactionCopyEntitlementByIndexOptions
{
	[Token(Token = "0x17000640")]
	[field: Token(Token = "0x40010E5")]
	[field: FieldOffset(Offset = "0x0")]
	public uint EntitlementIndex
	{
		[Token(Token = "0x60019EF")]
		[Address(RVA = "0x1BA8844", Offset = "0x1BA4844", Length = "0x8")]
		get;
		[Token(Token = "0x60019F0")]
		[Address(RVA = "0x1BA884C", Offset = "0x1BA484C", Length = "0x8")]
		set;
	}
}
