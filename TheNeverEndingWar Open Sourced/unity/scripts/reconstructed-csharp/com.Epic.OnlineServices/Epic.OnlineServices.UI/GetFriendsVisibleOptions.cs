using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000061")]
public struct GetFriendsVisibleOptions
{
	[Token(Token = "0x17000050")]
	[field: Token(Token = "0x4000208")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x1B4A9A0", Offset = "0x1B469A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x1B4A9A8", Offset = "0x1B469A8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
