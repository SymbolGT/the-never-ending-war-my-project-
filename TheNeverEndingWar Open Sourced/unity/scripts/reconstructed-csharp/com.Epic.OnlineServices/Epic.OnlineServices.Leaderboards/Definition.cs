using System;
using System.Runtime.CompilerServices;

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
		[CompilerGenerated]
		[Token(Token = "0x600155B")]
		[Address(RVA = "0x1B95888", Offset = "0x1B91888", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004EC")]
	[field: Token(Token = "0x4000D97")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String StatName
	{
		[Token(Token = "0x600155C")]
		[Address(RVA = "0x1B95890", Offset = "0x1B91890", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600155D")]
		[Address(RVA = "0x1B95898", Offset = "0x1B91898", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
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
	public unsafe DateTimeOffset? StartTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6001560")]
		[Address(RVA = "0x1B958B0", Offset = "0x1B918B0", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.Definition)+28]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001561")]
		[Address(RVA = "0x1B958C4", Offset = "0x1B918C4", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x170004EF")]
	[field: Token(Token = "0x4000D9A")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe DateTimeOffset? EndTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6001562")]
		[Address(RVA = "0x1B958D8", Offset = "0x1B918D8", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.Definition)+40]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001563")]
		[Address(RVA = "0x1B958EC", Offset = "0x1B918EC", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}
}
