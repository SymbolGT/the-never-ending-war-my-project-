using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005BF")]
public struct CopyOfferImageInfoByIndexOptions
{
	[Token(Token = "0x170005DB")]
	[field: Token(Token = "0x4000FCB")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001881")]
		[Address(RVA = "0x1BA1E88", Offset = "0x1B9DE88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001882")]
		[Address(RVA = "0x1BA1E90", Offset = "0x1B9DE90", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005DC")]
	[field: Token(Token = "0x4000FCC")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OfferId
	{
		[Token(Token = "0x6001883")]
		[Address(RVA = "0x1BA1E98", Offset = "0x1B9DE98", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001884")]
		[Address(RVA = "0x1BA1EA0", Offset = "0x1B9DEA0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005DD")]
	[field: Token(Token = "0x4000FCD")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ImageInfoIndex
	{
		[Token(Token = "0x6001885")]
		[Address(RVA = "0x1BA1EA8", Offset = "0x1B9DEA8", Length = "0x8")]
		get;
		[Token(Token = "0x6001886")]
		[Address(RVA = "0x1BA1EB0", Offset = "0x1B9DEB0", Length = "0x8")]
		set;
	}
}
