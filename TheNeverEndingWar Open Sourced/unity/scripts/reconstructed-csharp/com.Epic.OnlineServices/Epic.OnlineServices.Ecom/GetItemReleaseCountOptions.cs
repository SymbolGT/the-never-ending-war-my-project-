using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005D1")]
public struct GetItemReleaseCountOptions
{
	[Token(Token = "0x170005F0")]
	[field: Token(Token = "0x400103B")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018DC")]
		[Address(RVA = "0x1BA53C4", Offset = "0x1BA13C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018DD")]
		[Address(RVA = "0x1BA53CC", Offset = "0x1BA13CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005F1")]
	[field: Token(Token = "0x400103C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x60018DE")]
		[Address(RVA = "0x1BA53D4", Offset = "0x1BA13D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018DF")]
		[Address(RVA = "0x1BA53DC", Offset = "0x1BA13DC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
