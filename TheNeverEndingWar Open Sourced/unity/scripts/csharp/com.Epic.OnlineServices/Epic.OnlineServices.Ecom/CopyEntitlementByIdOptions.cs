using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005AB")]
public struct CopyEntitlementByIdOptions
{
	[Token(Token = "0x170005C3")]
	[field: Token(Token = "0x4000F91")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600183D")]
		[Address(RVA = "0x1BA13BC", Offset = "0x1B9D3BC", Length = "0x8")]
		get;
		[Token(Token = "0x600183E")]
		[Address(RVA = "0x1BA13C4", Offset = "0x1B9D3C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005C4")]
	[field: Token(Token = "0x4000F92")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String EntitlementId
	{
		[Token(Token = "0x600183F")]
		[Address(RVA = "0x1BA13CC", Offset = "0x1B9D3CC", Length = "0x8")]
		get;
		[Token(Token = "0x6001840")]
		[Address(RVA = "0x1BA13D4", Offset = "0x1B9D3D4", Length = "0x8")]
		set;
	}
}
