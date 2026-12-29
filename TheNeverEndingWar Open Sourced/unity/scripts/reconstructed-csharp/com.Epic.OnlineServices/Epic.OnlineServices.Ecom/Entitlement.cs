using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C9")]
public struct Entitlement
{
	[Token(Token = "0x170005E5")]
	[field: Token(Token = "0x4001021")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String EntitlementName
	{
		[Token(Token = "0x60018BF")]
		[Address(RVA = "0x1BA50EC", Offset = "0x1BA10EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018C0")]
		[Address(RVA = "0x1BA50F4", Offset = "0x1BA10F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E6")]
	[field: Token(Token = "0x4001022")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String EntitlementId
	{
		[Token(Token = "0x60018C1")]
		[Address(RVA = "0x1BA50FC", Offset = "0x1BA10FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018C2")]
		[Address(RVA = "0x1BA5104", Offset = "0x1BA1104", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E7")]
	[field: Token(Token = "0x4001023")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String CatalogItemId
	{
		[Token(Token = "0x60018C3")]
		[Address(RVA = "0x1BA510C", Offset = "0x1BA110C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018C4")]
		[Address(RVA = "0x1BA5114", Offset = "0x1BA1114", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E8")]
	[field: Token(Token = "0x4001024")]
	[field: FieldOffset(Offset = "0x18")]
	public int ServerIndex
	{
		[Token(Token = "0x60018C5")]
		[Address(RVA = "0x1BA511C", Offset = "0x1BA111C", Length = "0x8")]
		get;
		[Token(Token = "0x60018C6")]
		[Address(RVA = "0x1BA5124", Offset = "0x1BA1124", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005E9")]
	[field: Token(Token = "0x4001025")]
	[field: FieldOffset(Offset = "0x1C")]
	public bool Redeemed
	{
		[Token(Token = "0x60018C7")]
		[Address(RVA = "0x1BA512C", Offset = "0x1BA112C", Length = "0x8")]
		get;
		[Token(Token = "0x60018C8")]
		[Address(RVA = "0x1BA5134", Offset = "0x1BA1134", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170005EA")]
	[field: Token(Token = "0x4001026")]
	[field: FieldOffset(Offset = "0x20")]
	public long EndTimestamp
	{
		[Token(Token = "0x60018C9")]
		[Address(RVA = "0x1BA513C", Offset = "0x1BA113C", Length = "0x8")]
		get;
		[Token(Token = "0x60018CA")]
		[Address(RVA = "0x1BA5144", Offset = "0x1BA1144", Length = "0x8")]
		set;
	}
}
