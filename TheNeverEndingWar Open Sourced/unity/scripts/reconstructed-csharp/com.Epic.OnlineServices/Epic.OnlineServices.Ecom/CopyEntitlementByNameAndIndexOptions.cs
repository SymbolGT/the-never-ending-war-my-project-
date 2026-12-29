using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005AF")]
public struct CopyEntitlementByNameAndIndexOptions
{
	[Token(Token = "0x170005C7")]
	[field: Token(Token = "0x4000F9B")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001849")]
		[Address(RVA = "0x1BA15CC", Offset = "0x1B9D5CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600184A")]
		[Address(RVA = "0x1BA15D4", Offset = "0x1B9D5D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C8")]
	[field: Token(Token = "0x4000F9C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String EntitlementName
	{
		[Token(Token = "0x600184B")]
		[Address(RVA = "0x1BA15DC", Offset = "0x1B9D5DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600184C")]
		[Address(RVA = "0x1BA15E4", Offset = "0x1B9D5E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005C9")]
	[field: Token(Token = "0x4000F9D")]
	[field: FieldOffset(Offset = "0x10")]
	public uint Index
	{
		[Token(Token = "0x600184D")]
		[Address(RVA = "0x1BA15EC", Offset = "0x1B9D5EC", Length = "0x8")]
		get;
		[Token(Token = "0x600184E")]
		[Address(RVA = "0x1BA15F4", Offset = "0x1B9D5F4", Length = "0x8")]
		set;
	}
}
