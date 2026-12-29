using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F1")]
public struct Definition
{
	[Token(Token = "0x170004EB")]
	[field: Token(Token = "0x4000D96")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LeaderboardId
	{
		[Token(Token = "0x600155A")]
		[Address(RVA = "0x1B95880", Offset = "0x1B91880", Length = "0x8")]
		get;
		[Token(Token = "0x600155B")]
		[Address(RVA = "0x1B95888", Offset = "0x1B91888", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004EC")]
	[field: Token(Token = "0x4000D97")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String StatName
	{
		[Token(Token = "0x600155C")]
		[Address(RVA = "0x1B95890", Offset = "0x1B91890", Length = "0x8")]
		get;
		[Token(Token = "0x600155D")]
		[Address(RVA = "0x1B95898", Offset = "0x1B91898", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004ED")]
	[field: Token(Token = "0x4000D98")]
	[field: FieldOffset(Offset = "0x10")]
	public LeaderboardAggregation Aggregation
	{
		[Token(Token = "0x600155E")]
		[Address(RVA = "0x1B958A0", Offset = "0x1B918A0", Length = "0x8")]
		get;
		[Token(Token = "0x600155F")]
		[Address(RVA = "0x1B958A8", Offset = "0x1B918A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004EE")]
	[field: Token(Token = "0x4000D99")]
	[field: FieldOffset(Offset = "0x18")]
	public DateTimeOffset? StartTime
	{
		[Token(Token = "0x6001560")]
		[Address(RVA = "0x1B958B0", Offset = "0x1B918B0", Length = "0x14")]
		get;
		[Token(Token = "0x6001561")]
		[Address(RVA = "0x1B958C4", Offset = "0x1B918C4", Length = "0x14")]
		set;
	}

	[Token(Token = "0x170004EF")]
	[field: Token(Token = "0x4000D9A")]
	[field: FieldOffset(Offset = "0x30")]
	public DateTimeOffset? EndTime
	{
		[Token(Token = "0x6001562")]
		[Address(RVA = "0x1B958D8", Offset = "0x1B918D8", Length = "0x14")]
		get;
		[Token(Token = "0x6001563")]
		[Address(RVA = "0x1B958EC", Offset = "0x1B918EC", Length = "0x14")]
		set;
	}
}
