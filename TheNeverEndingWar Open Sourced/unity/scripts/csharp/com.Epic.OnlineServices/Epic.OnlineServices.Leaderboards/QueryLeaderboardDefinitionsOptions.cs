using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050E")]
public struct QueryLeaderboardDefinitionsOptions
{
	[Token(Token = "0x17000504")]
	[field: Token(Token = "0x4000DDB")]
	[field: FieldOffset(Offset = "0x0")]
	public DateTimeOffset? StartTime
	{
		[Token(Token = "0x60015C1")]
		[Address(RVA = "0x1B97B80", Offset = "0x1B93B80", Length = "0x14")]
		get;
		[Token(Token = "0x60015C2")]
		[Address(RVA = "0x1B97B94", Offset = "0x1B93B94", Length = "0x14")]
		set;
	}

	[Token(Token = "0x17000505")]
	[field: Token(Token = "0x4000DDC")]
	[field: FieldOffset(Offset = "0x18")]
	public DateTimeOffset? EndTime
	{
		[Token(Token = "0x60015C3")]
		[Address(RVA = "0x1B97BA8", Offset = "0x1B93BA8", Length = "0x14")]
		get;
		[Token(Token = "0x60015C4")]
		[Address(RVA = "0x1B97BBC", Offset = "0x1B93BBC", Length = "0x14")]
		set;
	}

	[Token(Token = "0x17000506")]
	[field: Token(Token = "0x4000DDD")]
	[field: FieldOffset(Offset = "0x30")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60015C5")]
		[Address(RVA = "0x1B97BD0", Offset = "0x1B93BD0", Length = "0x8")]
		get;
		[Token(Token = "0x60015C6")]
		[Address(RVA = "0x1B97BD8", Offset = "0x1B93BD8", Length = "0x8")]
		set;
	}
}
