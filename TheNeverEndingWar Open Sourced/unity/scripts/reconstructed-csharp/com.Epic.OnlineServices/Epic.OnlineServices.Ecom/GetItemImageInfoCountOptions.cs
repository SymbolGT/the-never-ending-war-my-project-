using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005CF")]
public struct GetItemImageInfoCountOptions
{
	[Token(Token = "0x170005EE")]
	[field: Token(Token = "0x4001036")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018D6")]
		[Address(RVA = "0x1BA5340", Offset = "0x1BA1340", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018D7")]
		[Address(RVA = "0x1BA5348", Offset = "0x1BA1348", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005EF")]
	[field: Token(Token = "0x4001037")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ItemId
	{
		[Token(Token = "0x60018D8")]
		[Address(RVA = "0x1BA5350", Offset = "0x1BA1350", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60018D9")]
		[Address(RVA = "0x1BA5358", Offset = "0x1BA1358", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
