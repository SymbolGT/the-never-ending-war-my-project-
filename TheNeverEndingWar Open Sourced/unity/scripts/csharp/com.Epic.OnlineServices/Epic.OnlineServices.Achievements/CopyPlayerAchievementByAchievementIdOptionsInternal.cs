using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081A")]
internal struct CopyPlayerAchievementByAchievementIdOptionsInternal : ISettable<CopyPlayerAchievementByAchievementIdOptions>, IDisposable
{
	[Token(Token = "0x4001692")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001693")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001694")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x4001695")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x60021B3")]
	[Address(RVA = "0x1BC9000", Offset = "0x1BC5000", Length = "0x9C")]
	public void Set(ref CopyPlayerAchievementByAchievementIdOptions other)
	{
	}

	[Token(Token = "0x60021B4")]
	[Address(RVA = "0x1BCA1CC", Offset = "0x1BC61CC", Length = "0x70")]
	public void Dispose()
	{
	}
}
