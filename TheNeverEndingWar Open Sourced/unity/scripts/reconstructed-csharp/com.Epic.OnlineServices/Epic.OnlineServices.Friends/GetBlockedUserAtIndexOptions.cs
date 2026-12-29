using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000572")]
public struct GetBlockedUserAtIndexOptions
{
	[Token(Token = "0x17000568")]
	[field: Token(Token = "0x4000ED9")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001734")]
		[Address(RVA = "0x1B9E774", Offset = "0x1B9A774", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001735")]
		[Address(RVA = "0x1B9E77C", Offset = "0x1B9A77C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000569")]
	[field: Token(Token = "0x4000EDA")]
	[field: FieldOffset(Offset = "0x8")]
	public int Index
	{
		[Token(Token = "0x6001736")]
		[Address(RVA = "0x1B9E784", Offset = "0x1B9A784", Length = "0x8")]
		get;
		[Token(Token = "0x6001737")]
		[Address(RVA = "0x1B9E78C", Offset = "0x1B9A78C", Length = "0x8")]
		set;
	}
}
