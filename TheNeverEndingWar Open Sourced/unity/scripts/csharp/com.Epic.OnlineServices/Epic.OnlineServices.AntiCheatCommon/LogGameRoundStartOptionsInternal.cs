using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072C")]
internal struct LogGameRoundStartOptionsInternal : ISettable<LogGameRoundStartOptions>, IDisposable
{
	[Token(Token = "0x4001384")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001385")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SessionIdentifier;

	[Token(Token = "0x4001386")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LevelName;

	[Token(Token = "0x4001387")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ModeName;

	[Token(Token = "0x4001388")]
	[FieldOffset(Offset = "0x20")]
	private uint m_RoundTimeSeconds;

	[Token(Token = "0x4001389")]
	[FieldOffset(Offset = "0x24")]
	private AntiCheatCommonGameRoundCompetitionType m_CompetitionType;

	[Token(Token = "0x6001DCC")]
	[Address(RVA = "0x1BB7C34", Offset = "0x1BB3C34", Length = "0xB0")]
	public void Set(ref LogGameRoundStartOptions other)
	{
	}

	[Token(Token = "0x6001DCD")]
	[Address(RVA = "0x1BBAAAC", Offset = "0x1BB6AAC", Length = "0x70")]
	public void Dispose()
	{
	}
}
