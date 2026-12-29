using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000578")]
public struct GetFriendsCountOptions
{
	[Token(Token = "0x1700056D")]
	[field: Token(Token = "0x4000EE6")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001744")]
		[Address(RVA = "0x1B9E8CC", Offset = "0x1B9A8CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001745")]
		[Address(RVA = "0x1B9E8D4", Offset = "0x1B9A8D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
