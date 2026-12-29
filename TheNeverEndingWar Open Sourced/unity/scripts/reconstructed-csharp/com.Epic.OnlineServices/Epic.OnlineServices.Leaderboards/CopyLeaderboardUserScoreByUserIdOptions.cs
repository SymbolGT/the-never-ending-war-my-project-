using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004EF")]
public struct CopyLeaderboardUserScoreByUserIdOptions
{
	[Token(Token = "0x170004E9")]
	[field: Token(Token = "0x4000D91")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x6001554")]
		[Address(RVA = "0x1B95770", Offset = "0x1B91770", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001555")]
		[Address(RVA = "0x1B95778", Offset = "0x1B91778", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004EA")]
	[field: Token(Token = "0x4000D92")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String StatName
	{
		[Token(Token = "0x6001556")]
		[Address(RVA = "0x1B95780", Offset = "0x1B91780", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001557")]
		[Address(RVA = "0x1B95788", Offset = "0x1B91788", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
