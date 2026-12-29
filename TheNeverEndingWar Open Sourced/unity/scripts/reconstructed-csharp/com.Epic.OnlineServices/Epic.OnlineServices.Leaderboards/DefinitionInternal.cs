using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004F2")]
internal struct DefinitionInternal : IGettable<Definition>
{
	[Token(Token = "0x4000D9B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000D9C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LeaderboardId;

	[Token(Token = "0x4000D9D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_StatName;

	[Token(Token = "0x4000D9E")]
	[FieldOffset(Offset = "0x18")]
	private LeaderboardAggregation m_Aggregation;

	[Token(Token = "0x4000D9F")]
	[FieldOffset(Offset = "0x20")]
	private long m_StartTime;

	[Token(Token = "0x4000DA0")]
	[FieldOffset(Offset = "0x28")]
	private long m_EndTime;

	[Token(Token = "0x6001564")]
	[Address(RVA = "0x1B95900", Offset = "0x1B91900", Length = "0x114")]
	public unsafe void Get(out Definition other)
	{
		_ = 0;
		other.LeaderboardId__BackingField = null;
		other.Aggregation__BackingField = LeaderboardAggregation.Min;
		_ = 0;
		other.EndTime__BackingField = (DateTimeOffset?)(object)0;
		Helper.Get(m_LeaderboardId, out Utf8String to);
		other.LeaderboardId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_StatName, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		_ = m_Aggregation;
		Helper.Get(m_StartTime, out DateTimeOffset? _);
		_ = 0;
		Helper.Get(m_EndTime, out DateTimeOffset? _);
		_ = 0;
	}
}
