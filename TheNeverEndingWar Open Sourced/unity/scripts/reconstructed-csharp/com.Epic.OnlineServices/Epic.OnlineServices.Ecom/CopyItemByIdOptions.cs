using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B1")]
public struct CopyItemByIdOptions
{
	[Token(Token = "0x170005CA")]
	[field: Token(Token = "0x4000FA2")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001851")]
		[Address(RVA = "0x1BA16F8", Offset = "0x1B9D6F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001852")]
		[Address(RVA = "0x1BA1700", Offset = "0x1B9D700", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005CB")]
	[field: Token(Token = "0x4000FA3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x6001853")]
		[Address(RVA = "0x1BA1708", Offset = "0x1B9D708", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001854")]
		[Address(RVA = "0x1BA1710", Offset = "0x1B9D710", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
