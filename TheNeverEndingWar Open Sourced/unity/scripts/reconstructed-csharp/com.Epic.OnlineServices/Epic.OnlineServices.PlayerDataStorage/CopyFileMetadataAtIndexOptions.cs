using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000353")]
public struct CopyFileMetadataAtIndexOptions
{
	[Token(Token = "0x17000347")]
	[field: Token(Token = "0x40009A0")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F46")]
		[Address(RVA = "0x1B7AAC8", Offset = "0x1B76AC8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F47")]
		[Address(RVA = "0x1B7AAD0", Offset = "0x1B76AD0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000348")]
	[field: Token(Token = "0x40009A1")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Index
	{
		[Token(Token = "0x6000F48")]
		[Address(RVA = "0x1B7AAD8", Offset = "0x1B76AD8", Length = "0x8")]
		get;
		[Token(Token = "0x6000F49")]
		[Address(RVA = "0x1B7AAE0", Offset = "0x1B76AE0", Length = "0x8")]
		set;
	}
}
