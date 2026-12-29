using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000AF")]
public struct CopyFileMetadataAtIndexOptions
{
	[Token(Token = "0x17000097")]
	[field: Token(Token = "0x400033D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x1B4F66C", Offset = "0x1B4B66C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x1B4F674", Offset = "0x1B4B674", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000098")]
	[field: Token(Token = "0x400033E")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Index
	{
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x1B4F67C", Offset = "0x1B4B67C", Length = "0x8")]
		get;
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x1B4F684", Offset = "0x1B4B684", Length = "0x8")]
		set;
	}
}
