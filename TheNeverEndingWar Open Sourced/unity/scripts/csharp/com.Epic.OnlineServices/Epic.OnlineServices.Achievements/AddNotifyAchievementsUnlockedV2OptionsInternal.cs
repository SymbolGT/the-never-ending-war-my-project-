using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000810")]
internal struct AddNotifyAchievementsUnlockedV2OptionsInternal : ISettable<AddNotifyAchievementsUnlockedV2Options>, IDisposable
{
	[Token(Token = "0x4001682")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x600219B")]
	[Address(RVA = "0x1BC89A8", Offset = "0x1BC49A8", Length = "0xC")]
	public void Set(ref AddNotifyAchievementsUnlockedV2Options other)
	{
	}

	[Token(Token = "0x600219C")]
	[Address(RVA = "0x1BCA0A0", Offset = "0x1BC60A0", Length = "0x4")]
	public void Dispose()
	{
	}
}
