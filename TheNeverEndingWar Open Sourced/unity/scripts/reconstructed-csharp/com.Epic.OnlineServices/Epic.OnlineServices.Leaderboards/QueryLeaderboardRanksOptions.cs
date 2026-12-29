using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000510")]
public struct QueryLeaderboardRanksOptions
{
	[Token(Token = "0x17000507")]
	[field: Token(Token = "0x4000DE2")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LeaderboardId
	{
		[Token(Token = "0x60015C9")]
		[Address(RVA = "0x1B97C38", Offset = "0x1B93C38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015CA")]
		[Address(RVA = "0x1B97C40", Offset = "0x1B93C40", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000508")]
	[field: Token(Token = "0x4000DE3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60015CB")]
		[Address(RVA = "0x1B97C48", Offset = "0x1B93C48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015CC")]
		[Address(RVA = "0x1B97C50", Offset = "0x1B93C50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
