using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000355")]
public struct CopyFileMetadataByFilenameOptions
{
	[Token(Token = "0x17000349")]
	[field: Token(Token = "0x40009A5")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F4C")]
		[Address(RVA = "0x1B7ABC8", Offset = "0x1B76BC8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F4D")]
		[Address(RVA = "0x1B7ABD0", Offset = "0x1B76BD0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700034A")]
	[field: Token(Token = "0x40009A6")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6000F4E")]
		[Address(RVA = "0x1B7ABD8", Offset = "0x1B76BD8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F4F")]
		[Address(RVA = "0x1B7ABE0", Offset = "0x1B76BE0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
