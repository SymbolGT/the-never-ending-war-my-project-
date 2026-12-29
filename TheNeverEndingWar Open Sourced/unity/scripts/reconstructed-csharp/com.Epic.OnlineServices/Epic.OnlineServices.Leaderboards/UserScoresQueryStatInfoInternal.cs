using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x2000515")]
internal struct UserScoresQueryStatInfoInternal : ISettable<UserScoresQueryStatInfo>, IDisposable
{
	[Token(Token = "0x4000DF6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000DF7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_StatName;

	[Token(Token = "0x4000DF8")]
	[FieldOffset(Offset = "0x10")]
	private LeaderboardAggregation m_Aggregation;

	[Token(Token = "0x60015DF")]
	[Address(RVA = "0x1B97DCC", Offset = "0x1B93DCC", Length = "0x88")]
	public void Set(ref UserScoresQueryStatInfo other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.StatName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<UserScoresQueryStatInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_Aggregation = other.Aggregation__BackingField;
	}

	[Token(Token = "0x60015E0")]
	[Address(RVA = "0x1B97E54", Offset = "0x1B93E54", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<UserScoresQueryStatInfoInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
