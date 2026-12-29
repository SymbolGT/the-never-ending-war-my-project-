using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A8")]
public struct CheckoutOptions
{
	[Token(Token = "0x170005BF")]
	[field: Token(Token = "0x4000F83")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001833")]
		[Address(RVA = "0x1BA1248", Offset = "0x1B9D248", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001834")]
		[Address(RVA = "0x1BA1250", Offset = "0x1B9D250", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C0")]
	[field: Token(Token = "0x4000F84")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String OverrideCatalogNamespace
	{
		[Token(Token = "0x6001835")]
		[Address(RVA = "0x1BA1258", Offset = "0x1B9D258", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001836")]
		[Address(RVA = "0x1BA1260", Offset = "0x1B9D260", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C1")]
	[field: Token(Token = "0x4000F85")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe CheckoutEntry[] Entries
	{
		[Token(Token = "0x6001837")]
		[Address(RVA = "0x1BA1268", Offset = "0x1B9D268", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001838")]
		[Address(RVA = "0x1BA1270", Offset = "0x1B9D270", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C2")]
	[field: Token(Token = "0x4000F86")]
	[field: FieldOffset(Offset = "0x18")]
	public CheckoutOrientation PreferredOrientation
	{
		[Token(Token = "0x6001839")]
		[Address(RVA = "0x1BA1278", Offset = "0x1B9D278", Length = "0x8")]
		get;
		[Token(Token = "0x600183A")]
		[Address(RVA = "0x1BA1280", Offset = "0x1B9D280", Length = "0x8")]
		set;
	}
}
