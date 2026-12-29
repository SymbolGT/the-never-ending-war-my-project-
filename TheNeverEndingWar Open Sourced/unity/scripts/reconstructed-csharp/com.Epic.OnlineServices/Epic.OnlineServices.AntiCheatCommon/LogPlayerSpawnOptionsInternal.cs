using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000732")]
internal struct LogPlayerSpawnOptionsInternal : ISettable<LogPlayerSpawnOptions>, IDisposable
{
	[Token(Token = "0x4001395")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001396")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SpawnedPlayerHandle;

	[Token(Token = "0x4001397")]
	[FieldOffset(Offset = "0x10")]
	private uint m_TeamId;

	[Token(Token = "0x4001398")]
	[FieldOffset(Offset = "0x14")]
	private uint m_CharacterId;

	[Token(Token = "0x6001DDE")]
	[Address(RVA = "0x1BB7EF4", Offset = "0x1BB3EF4", Length = "0x24")]
	public void Set(ref LogPlayerSpawnOptions other)
	{
		m_ApiVersion = 1;
		m_SpawnedPlayerHandle = other.SpawnedPlayerHandle__BackingField;
		m_TeamId = other.TeamId__BackingField;
		m_CharacterId = other.CharacterId__BackingField;
	}

	[Token(Token = "0x6001DDF")]
	[Address(RVA = "0x1BBAB84", Offset = "0x1BB6B84", Length = "0x4")]
	public void Dispose()
	{
	}
}
