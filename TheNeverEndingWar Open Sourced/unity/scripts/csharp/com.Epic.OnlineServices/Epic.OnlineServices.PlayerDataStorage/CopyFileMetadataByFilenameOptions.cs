using Cpp2ILInjected;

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
		[Token(Token = "0x6000F4D")]
		[Address(RVA = "0x1B7ABD0", Offset = "0x1B76BD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700034A")]
	[field: Token(Token = "0x40009A6")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String Filename
	{
		[Token(Token = "0x6000F4E")]
		[Address(RVA = "0x1B7ABD8", Offset = "0x1B76BD8", Length = "0x8")]
		get;
		[Token(Token = "0x6000F4F")]
		[Address(RVA = "0x1B7ABE0", Offset = "0x1B76BE0", Length = "0x8")]
		set;
	}
}
