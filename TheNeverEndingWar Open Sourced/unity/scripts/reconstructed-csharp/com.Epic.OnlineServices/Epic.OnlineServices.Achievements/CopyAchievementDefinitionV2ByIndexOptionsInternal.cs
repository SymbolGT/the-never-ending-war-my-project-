using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000818")]
internal struct CopyAchievementDefinitionV2ByIndexOptionsInternal : ISettable<CopyAchievementDefinitionV2ByIndexOptions>, IDisposable
{
	[Token(Token = "0x400168D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400168E")]
	[FieldOffset(Offset = "0x4")]
	private uint m_AchievementIndex;

	[Token(Token = "0x60021AB")]
	[Address(RVA = "0x1BC8F04", Offset = "0x1BC4F04", Length = "0x14")]
	public void Set(ref CopyAchievementDefinitionV2ByIndexOptions other)
	{
		m_ApiVersion = 2;
		m_AchievementIndex = other.AchievementIndex__BackingField;
	}

	[Token(Token = "0x60021AC")]
	[Address(RVA = "0x1BCA198", Offset = "0x1BC6198", Length = "0x4")]
	public void Dispose()
	{
	}
}
