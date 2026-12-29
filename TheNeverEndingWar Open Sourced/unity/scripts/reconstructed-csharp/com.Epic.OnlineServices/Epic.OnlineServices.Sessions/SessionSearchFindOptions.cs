using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A8")]
public struct SessionSearchFindOptions
{
	[Token(Token = "0x17000182")]
	[field: Token(Token = "0x4000544")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60008CA")]
		[Address(RVA = "0x1B5DA44", Offset = "0x1B59A44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60008CB")]
		[Address(RVA = "0x1B5DA4C", Offset = "0x1B59A4C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
