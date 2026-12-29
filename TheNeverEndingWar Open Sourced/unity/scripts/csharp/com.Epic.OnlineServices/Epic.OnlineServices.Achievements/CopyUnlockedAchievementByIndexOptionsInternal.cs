using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000820")]
internal struct CopyUnlockedAchievementByIndexOptionsInternal : ISettable<CopyUnlockedAchievementByIndexOptions>, IDisposable
{
	[Token(Token = "0x40016A4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016A5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016A6")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AchievementIndex;

	[Token(Token = "0x60021C7")]
	[Address(RVA = "0x1BC9474", Offset = "0x1BC5474", Length = "0x88")]
	public void Set(ref CopyUnlockedAchievementByIndexOptions other)
	{
	}

	[Token(Token = "0x60021C8")]
	[Address(RVA = "0x1BCA374", Offset = "0x1BC6374", Length = "0x58")]
	public void Dispose()
	{
	}
}
