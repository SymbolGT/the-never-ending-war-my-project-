using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DB")]
public struct GetOfferItemCountOptions
{
	[Token(Token = "0x170005F8")]
	[field: Token(Token = "0x4001050")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018F6")]
		[Address(RVA = "0x1BA5614", Offset = "0x1BA1614", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018F7")]
		[Address(RVA = "0x1BA561C", Offset = "0x1BA161C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005F9")]
	[field: Token(Token = "0x4001051")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OfferId
	{
		[Token(Token = "0x60018F8")]
		[Address(RVA = "0x1BA5624", Offset = "0x1BA1624", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018F9")]
		[Address(RVA = "0x1BA562C", Offset = "0x1BA162C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
