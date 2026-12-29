using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060E")]
public struct QueryOwnershipOptions
{
	[Token(Token = "0x1700062A")]
	[field: Token(Token = "0x40010B2")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019B2")]
		[Address(RVA = "0x1BA804C", Offset = "0x1BA404C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019B3")]
		[Address(RVA = "0x1BA8054", Offset = "0x1BA4054", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700062B")]
	[field: Token(Token = "0x40010B3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] CatalogItemIds
	{
		[Token(Token = "0x60019B4")]
		[Address(RVA = "0x1BA805C", Offset = "0x1BA405C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019B5")]
		[Address(RVA = "0x1BA8064", Offset = "0x1BA4064", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700062C")]
	[field: Token(Token = "0x40010B4")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String CatalogNamespace
	{
		[Token(Token = "0x60019B6")]
		[Address(RVA = "0x1BA806C", Offset = "0x1BA406C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019B7")]
		[Address(RVA = "0x1BA8074", Offset = "0x1BA4074", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
