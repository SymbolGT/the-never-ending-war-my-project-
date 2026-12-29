using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C1")]
public struct CopyOfferItemByIndexOptions
{
	[Token(Token = "0x170005DE")]
	[field: Token(Token = "0x4000FD2")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001889")]
		[Address(RVA = "0x1BA1FB4", Offset = "0x1B9DFB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600188A")]
		[Address(RVA = "0x1BA1FBC", Offset = "0x1B9DFBC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005DF")]
	[field: Token(Token = "0x4000FD3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OfferId
	{
		[Token(Token = "0x600188B")]
		[Address(RVA = "0x1BA1FC4", Offset = "0x1B9DFC4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600188C")]
		[Address(RVA = "0x1BA1FCC", Offset = "0x1B9DFCC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005E0")]
	[field: Token(Token = "0x4000FD4")]
	[field: FieldOffset(Offset = "0x10")]
	public uint ItemIndex
	{
		[Token(Token = "0x600188D")]
		[Address(RVA = "0x1BA1FD4", Offset = "0x1B9DFD4", Length = "0x8")]
		get;
		[Token(Token = "0x600188E")]
		[Address(RVA = "0x1BA1FDC", Offset = "0x1B9DFDC", Length = "0x8")]
		set;
	}
}
