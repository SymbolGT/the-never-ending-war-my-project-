using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000594")]
public struct QueryFriendsOptions
{
	[Token(Token = "0x17000585")]
	[field: Token(Token = "0x4000F0C")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017AE")]
		[Address(RVA = "0x1BA0494", Offset = "0x1B9C494", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017AF")]
		[Address(RVA = "0x1BA049C", Offset = "0x1B9C49C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
