using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000069")]
public struct HideFriendsOptions
{
	[Token(Token = "0x17000055")]
	[field: Token(Token = "0x4000213")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x1B4ABCC", Offset = "0x1B46BCC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x1B4ABD4", Offset = "0x1B46BD4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
