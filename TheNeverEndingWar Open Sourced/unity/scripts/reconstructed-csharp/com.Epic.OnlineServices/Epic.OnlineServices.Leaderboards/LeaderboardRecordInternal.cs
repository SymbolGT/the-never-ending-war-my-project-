using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FB")]
internal struct LeaderboardRecordInternal : IGettable<LeaderboardRecord>
{
	[Token(Token = "0x4000DAF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DB0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000DB1")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Rank;

	[Token(Token = "0x4000DB2")]
	[FieldOffset(Offset = "0x14")]
	private int m_Score;

	[Token(Token = "0x4000DB3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_UserDisplayName;

	[Token(Token = "0x6001575")]
	[Address(RVA = "0x1B95B58", Offset = "0x1B91B58", Length = "0xDC")]
	public unsafe void Get(out LeaderboardRecord other)
	{
		other.Rank__BackingField = 0u;
		other.UserDisplayName__BackingField = null;
		other.UserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Method not found @1EA0CC8
		ProductUserId productUserId = default;
		other.UserId__BackingField = productUserId;
		// not recovered: Method not found @1833880
		other.Rank__BackingField = m_Rank;
		other.Score__BackingField = m_Score;
		Helper.Get(m_UserDisplayName, out Utf8String to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to;
		// not recovered: Method not found @1833880
	}
}
