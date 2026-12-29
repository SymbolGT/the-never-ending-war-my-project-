using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C3")]
public struct CopyTransactionByIdOptions
{
	[Token(Token = "0x170005E1")]
	[field: Token(Token = "0x4000FD9")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001891")]
		[Address(RVA = "0x1BA20E0", Offset = "0x1B9E0E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001892")]
		[Address(RVA = "0x1BA20E8", Offset = "0x1B9E0E8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E2")]
	[field: Token(Token = "0x4000FDA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String TransactionId
	{
		[Token(Token = "0x6001893")]
		[Address(RVA = "0x1BA20F0", Offset = "0x1B9E0F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001894")]
		[Address(RVA = "0x1BA20F8", Offset = "0x1B9E0F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
