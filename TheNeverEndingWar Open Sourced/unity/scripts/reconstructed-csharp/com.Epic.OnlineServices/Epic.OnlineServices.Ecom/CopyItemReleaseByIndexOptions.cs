using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005B5")]
public struct CopyItemReleaseByIndexOptions
{
	[Token(Token = "0x170005CF")]
	[field: Token(Token = "0x4000FAE")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600185F")]
		[Address(RVA = "0x1BA1934", Offset = "0x1B9D934", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001860")]
		[Address(RVA = "0x1BA193C", Offset = "0x1B9D93C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005D0")]
	[field: Token(Token = "0x4000FAF")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x6001861")]
		[Address(RVA = "0x1BA1944", Offset = "0x1B9D944", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001862")]
		[Address(RVA = "0x1BA194C", Offset = "0x1B9D94C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005D1")]
	[field: Token(Token = "0x4000FB0")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ReleaseIndex
	{
		[Token(Token = "0x6001863")]
		[Address(RVA = "0x1BA1954", Offset = "0x1B9D954", Length = "0x8")]
		get;
		[Token(Token = "0x6001864")]
		[Address(RVA = "0x1BA195C", Offset = "0x1B9D95C", Length = "0x8")]
		set;
	}
}
