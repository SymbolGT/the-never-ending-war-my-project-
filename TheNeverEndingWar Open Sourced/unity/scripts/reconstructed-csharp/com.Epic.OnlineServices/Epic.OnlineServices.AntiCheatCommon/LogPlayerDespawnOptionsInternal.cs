using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072E")]
internal struct LogPlayerDespawnOptionsInternal : ISettable<LogPlayerDespawnOptions>, IDisposable
{
	[Token(Token = "0x400138B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400138C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_DespawnedPlayerHandle;

	[Token(Token = "0x6001DD0")]
	[Address(RVA = "0x1BB7D80", Offset = "0x1BB3D80", Length = "0x14")]
	public void Set(ref LogPlayerDespawnOptions other)
	{
		m_ApiVersion = 1;
		m_DespawnedPlayerHandle = other.DespawnedPlayerHandle__BackingField;
	}

	[Token(Token = "0x6001DD1")]
	[Address(RVA = "0x1BBAB2C", Offset = "0x1BB6B2C", Length = "0x4")]
	public void Dispose()
	{
	}
}
