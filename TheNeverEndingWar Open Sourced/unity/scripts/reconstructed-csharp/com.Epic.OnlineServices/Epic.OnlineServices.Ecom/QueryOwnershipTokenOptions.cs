using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000612")]
public struct QueryOwnershipTokenOptions
{
	[Token(Token = "0x17000632")]
	[field: Token(Token = "0x40010C2")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019C6")]
		[Address(RVA = "0x1BA8250", Offset = "0x1BA4250", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019C7")]
		[Address(RVA = "0x1BA8258", Offset = "0x1BA4258", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000633")]
	[field: Token(Token = "0x40010C3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] CatalogItemIds
	{
		[Token(Token = "0x60019C8")]
		[Address(RVA = "0x1BA8260", Offset = "0x1BA4260", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019C9")]
		[Address(RVA = "0x1BA8268", Offset = "0x1BA4268", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000634")]
	[field: Token(Token = "0x40010C4")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String CatalogNamespace
	{
		[Token(Token = "0x60019CA")]
		[Address(RVA = "0x1BA8270", Offset = "0x1BA4270", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019CB")]
		[Address(RVA = "0x1BA8278", Offset = "0x1BA4278", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
