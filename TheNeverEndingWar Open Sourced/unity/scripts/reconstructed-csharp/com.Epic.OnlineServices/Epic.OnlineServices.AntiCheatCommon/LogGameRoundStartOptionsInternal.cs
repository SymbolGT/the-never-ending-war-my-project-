using System;
using System.Runtime.CompilerServices;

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
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.SessionIdentifier__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.LevelName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.ModeName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		m_RoundTimeSeconds = other.RoundTimeSeconds__BackingField;
		m_CompetitionType = other.CompetitionType__BackingField;
	}

	[Token(Token = "0x6001DCD")]
	[Address(RVA = "0x1BBAAAC", Offset = "0x1BB6AAC", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogGameRoundStartOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
