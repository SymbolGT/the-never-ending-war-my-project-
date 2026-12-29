using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005BB")]
public struct CopyOfferByIdOptions
{
	[Token(Token = "0x170005D7")]
	[field: Token(Token = "0x4000FC1")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001875")]
		[Address(RVA = "0x1BA1C78", Offset = "0x1B9DC78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001876")]
		[Address(RVA = "0x1BA1C80", Offset = "0x1B9DC80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005D8")]
	[field: Token(Token = "0x4000FC2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OfferId
	{
		[Token(Token = "0x6001877")]
		[Address(RVA = "0x1BA1C88", Offset = "0x1B9DC88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001878")]
		[Address(RVA = "0x1BA1C90", Offset = "0x1B9DC90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
