using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000367")]
public struct GetFileMetadataCountOptions
{
	[Token(Token = "0x17000368")]
	[field: Token(Token = "0x40009E0")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F9B")]
		[Address(RVA = "0x1B7B664", Offset = "0x1B77664", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F9C")]
		[Address(RVA = "0x1B7B66C", Offset = "0x1B7766C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
