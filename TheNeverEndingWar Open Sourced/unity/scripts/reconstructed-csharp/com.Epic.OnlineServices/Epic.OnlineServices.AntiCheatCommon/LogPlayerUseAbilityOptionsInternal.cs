using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000738")]
internal struct LogPlayerUseAbilityOptionsInternal : ISettable<LogPlayerUseAbilityOptions>, IDisposable
{
	[Token(Token = "0x40013D3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013D4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlayerHandle;

	[Token(Token = "0x40013D5")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AbilityId;

	[Token(Token = "0x40013D6")]
	[FieldOffset(Offset = "0x14")]
	private uint m_AbilityDurationMs;

	[Token(Token = "0x40013D7")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AbilityCooldownMs;

	[Token(Token = "0x6001E20")]
	[Address(RVA = "0x1BB841C", Offset = "0x1BB441C", Length = "0x2C")]
	public void Set(ref LogPlayerUseAbilityOptions other)
	{
		m_ApiVersion = 1;
		m_PlayerHandle = other.PlayerHandle__BackingField;
		m_AbilityId = other.AbilityId__BackingField;
		m_AbilityDurationMs = other.AbilityDurationMs__BackingField;
		m_AbilityCooldownMs = other.AbilityCooldownMs__BackingField;
	}

	[Token(Token = "0x6001E21")]
	[Address(RVA = "0x1BBAF20", Offset = "0x1BB6F20", Length = "0x4")]
	public void Dispose()
	{
	}
}
