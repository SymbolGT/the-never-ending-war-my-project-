using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081C")]
internal struct CopyPlayerAchievementByIndexOptionsInternal : ISettable<CopyPlayerAchievementByIndexOptions>, IDisposable
{
	[Token(Token = "0x4001699")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400169A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x400169B")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AchievementIndex;

	[Token(Token = "0x400169C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60021BB")]
	[Address(RVA = "0x1BC9184", Offset = "0x1BC5184", Length = "0x94")]
	public void Set(ref CopyPlayerAchievementByIndexOptions other)
	{
	}

	[Token(Token = "0x60021BC")]
	[Address(RVA = "0x1BCA26C", Offset = "0x1BC626C", Length = "0x64")]
	public void Dispose()
	{
	}
}
