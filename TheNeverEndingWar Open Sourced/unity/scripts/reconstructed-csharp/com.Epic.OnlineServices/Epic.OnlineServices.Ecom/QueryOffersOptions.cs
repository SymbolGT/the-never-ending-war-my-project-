using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000606")]
public struct QueryOffersOptions
{
	[Token(Token = "0x1700061C")]
	[field: Token(Token = "0x4001095")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600198E")]
		[Address(RVA = "0x1BA7C44", Offset = "0x1BA3C44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600198F")]
		[Address(RVA = "0x1BA7C4C", Offset = "0x1BA3C4C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700061D")]
	[field: Token(Token = "0x4001096")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OverrideCatalogNamespace
	{
		[Token(Token = "0x6001990")]
		[Address(RVA = "0x1BA7C54", Offset = "0x1BA3C54", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001991")]
		[Address(RVA = "0x1BA7C5C", Offset = "0x1BA3C5C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
