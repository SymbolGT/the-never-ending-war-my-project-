using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B3")]
public struct CopyItemImageInfoByIndexOptions
{
	[Token(Token = "0x170005CC")]
	[field: Token(Token = "0x4000FA7")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001857")]
		[Address(RVA = "0x1BA1808", Offset = "0x1B9D808", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001858")]
		[Address(RVA = "0x1BA1810", Offset = "0x1B9D810", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005CD")]
	[field: Token(Token = "0x4000FA8")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x6001859")]
		[Address(RVA = "0x1BA1818", Offset = "0x1B9D818", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600185A")]
		[Address(RVA = "0x1BA1820", Offset = "0x1B9D820", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005CE")]
	[field: Token(Token = "0x4000FA9")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ImageInfoIndex
	{
		[Token(Token = "0x600185B")]
		[Address(RVA = "0x1BA1828", Offset = "0x1B9D828", Length = "0x8")]
		get;
		[Token(Token = "0x600185C")]
		[Address(RVA = "0x1BA1830", Offset = "0x1B9D830", Length = "0x8")]
		set;
	}
}
