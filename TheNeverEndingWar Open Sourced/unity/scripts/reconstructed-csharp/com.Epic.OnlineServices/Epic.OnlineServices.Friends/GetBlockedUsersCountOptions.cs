using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000574")]
public struct GetBlockedUsersCountOptions
{
	[Token(Token = "0x1700056A")]
	[field: Token(Token = "0x4000EDE")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600173A")]
		[Address(RVA = "0x1B9E7EC", Offset = "0x1B9A7EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600173B")]
		[Address(RVA = "0x1B9E7F4", Offset = "0x1B9A7F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
