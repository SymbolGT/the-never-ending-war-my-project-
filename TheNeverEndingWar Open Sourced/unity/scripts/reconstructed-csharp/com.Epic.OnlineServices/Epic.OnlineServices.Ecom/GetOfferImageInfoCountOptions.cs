using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D9")]
public struct GetOfferImageInfoCountOptions
{
	[Token(Token = "0x170005F6")]
	[field: Token(Token = "0x400104B")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018F0")]
		[Address(RVA = "0x1BA5590", Offset = "0x1BA1590", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018F1")]
		[Address(RVA = "0x1BA5598", Offset = "0x1BA1598", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005F7")]
	[field: Token(Token = "0x400104C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OfferId
	{
		[Token(Token = "0x60018F2")]
		[Address(RVA = "0x1BA55A0", Offset = "0x1BA15A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018F3")]
		[Address(RVA = "0x1BA55A8", Offset = "0x1BA15A8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
