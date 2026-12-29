using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000BB")]
public struct GetFileMetadataCountOptions
{
	[Token(Token = "0x170000AA")]
	[field: Token(Token = "0x4000363")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x1B4FCCC", Offset = "0x1B4BCCC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x1B4FCD4", Offset = "0x1B4BCD4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
