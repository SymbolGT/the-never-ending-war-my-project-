using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x200050E")]
public struct QueryLeaderboardDefinitionsOptions
{
	[Token(Token = "0x17000504")]
	[field: Token(Token = "0x4000DDB")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe DateTimeOffset? StartTime
	{
		[CompilerGenerated]
		[Token(Token = "0x60015C1")]
		[Address(RVA = "0x1B97B80", Offset = "0x1B93B80", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.QueryLeaderboardDefinitionsOptions)+10]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60015C2")]
		[Address(RVA = "0x1B97B94", Offset = "0x1B93B94", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000505")]
	[field: Token(Token = "0x4000DDC")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe DateTimeOffset? EndTime
	{
		[CompilerGenerated]
		[Token(Token = "0x60015C3")]
		[Address(RVA = "0x1B97BA8", Offset = "0x1B93BA8", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.QueryLeaderboardDefinitionsOptions)+28]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60015C4")]
		[Address(RVA = "0x1B97BBC", Offset = "0x1B93BBC", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000506")]
	[field: Token(Token = "0x4000DDD")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60015C5")]
		[Address(RVA = "0x1B97BD0", Offset = "0x1B93BD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015C6")]
		[Address(RVA = "0x1B97BD8", Offset = "0x1B93BD8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
