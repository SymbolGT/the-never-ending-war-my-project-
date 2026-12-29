using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D3")]
public struct QueryFileListOptions
{
	[Token(Token = "0x170000BA")]
	[field: Token(Token = "0x400037A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x1B51B64", Offset = "0x1B4DB64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x1B51B6C", Offset = "0x1B4DB6C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000BB")]
	[field: Token(Token = "0x400037B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] ListOfTags
	{
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x1B51B74", Offset = "0x1B4DB74", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x1B51B7C", Offset = "0x1B4DB7C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
