using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D5")]
public struct QueryFileOptions
{
	[Token(Token = "0x170000BC")]
	[field: Token(Token = "0x4000380")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x1B51C6C", Offset = "0x1B4DC6C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x1B51C74", Offset = "0x1B4DC74", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000BD")]
	[field: Token(Token = "0x4000381")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x1B51C7C", Offset = "0x1B4DC7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x1B51C84", Offset = "0x1B4DC84", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
