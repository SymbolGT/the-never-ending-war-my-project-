using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000512")]
public struct QueryLeaderboardUserScoresOptions
{
	[Token(Token = "0x17000509")]
	[field: Token(Token = "0x4000DE7")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId[] UserIds
	{
		[Token(Token = "0x60015CF")]
		[Address(RVA = "0x1B97CBC", Offset = "0x1B93CBC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015D0")]
		[Address(RVA = "0x1B97CC4", Offset = "0x1B93CC4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700050A")]
	[field: Token(Token = "0x4000DE8")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe UserScoresQueryStatInfo[] StatInfo
	{
		[Token(Token = "0x60015D1")]
		[Address(RVA = "0x1B97CCC", Offset = "0x1B93CCC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015D2")]
		[Address(RVA = "0x1B97CD4", Offset = "0x1B93CD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700050B")]
	[field: Token(Token = "0x4000DE9")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe DateTimeOffset? StartTime
	{
		[CompilerGenerated]
		[Token(Token = "0x60015D3")]
		[Address(RVA = "0x1B97CDC", Offset = "0x1B93CDC", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.QueryLeaderboardUserScoresOptions)+20]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60015D4")]
		[Address(RVA = "0x1B97CF0", Offset = "0x1B93CF0", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x1700050C")]
	[field: Token(Token = "0x4000DEA")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe DateTimeOffset? EndTime
	{
		[CompilerGenerated]
		[Token(Token = "0x60015D5")]
		[Address(RVA = "0x1B97D04", Offset = "0x1B93D04", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Leaderboards.QueryLeaderboardUserScoresOptions)+38]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60015D6")]
		[Address(RVA = "0x1B97D18", Offset = "0x1B93D18", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x1700050D")]
	[field: Token(Token = "0x4000DEB")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60015D7")]
		[Address(RVA = "0x1B97D2C", Offset = "0x1B93D2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015D8")]
		[Address(RVA = "0x1B97D34", Offset = "0x1B93D34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
