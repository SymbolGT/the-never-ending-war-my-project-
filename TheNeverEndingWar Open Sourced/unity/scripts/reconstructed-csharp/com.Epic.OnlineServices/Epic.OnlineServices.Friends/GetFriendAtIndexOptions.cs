using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000576")]
public struct GetFriendAtIndexOptions
{
	[Token(Token = "0x1700056B")]
	[field: Token(Token = "0x4000EE1")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600173E")]
		[Address(RVA = "0x1B9E854", Offset = "0x1B9A854", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600173F")]
		[Address(RVA = "0x1B9E85C", Offset = "0x1B9A85C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700056C")]
	[field: Token(Token = "0x4000EE2")]
	[field: FieldOffset(Offset = "0x8")]
	public int Index
	{
		[Token(Token = "0x6001740")]
		[Address(RVA = "0x1B9E864", Offset = "0x1B9A864", Length = "0x8")]
		get;
		[Token(Token = "0x6001741")]
		[Address(RVA = "0x1B9E86C", Offset = "0x1B9A86C", Length = "0x8")]
		set;
	}
}
