using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000814")]
internal struct CopyAchievementDefinitionByIndexOptionsInternal : ISettable<CopyAchievementDefinitionByIndexOptions>, IDisposable
{
	[Token(Token = "0x4001687")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001688")]
	[FieldOffset(Offset = "0x4")]
	private uint m_AchievementIndex;

	[Token(Token = "0x60021A3")]
	[Address(RVA = "0x1BC8CAC", Offset = "0x1BC4CAC", Length = "0x14")]
	public void Set(ref CopyAchievementDefinitionByIndexOptions other)
	{
		m_ApiVersion = 1;
		m_AchievementIndex = other.AchievementIndex__BackingField;
	}

	[Token(Token = "0x60021A4")]
	[Address(RVA = "0x1BCA11C", Offset = "0x1BC611C", Length = "0x4")]
	public void Dispose()
	{
	}
}
