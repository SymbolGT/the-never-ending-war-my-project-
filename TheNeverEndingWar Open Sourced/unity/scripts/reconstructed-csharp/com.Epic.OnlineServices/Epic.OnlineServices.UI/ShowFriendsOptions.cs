using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A6")]
public struct ShowFriendsOptions
{
	[Token(Token = "0x1700008D")]
	[field: Token(Token = "0x400030F")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x1B4DBEC", Offset = "0x1B49BEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x1B4DBF4", Offset = "0x1B49BF4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
