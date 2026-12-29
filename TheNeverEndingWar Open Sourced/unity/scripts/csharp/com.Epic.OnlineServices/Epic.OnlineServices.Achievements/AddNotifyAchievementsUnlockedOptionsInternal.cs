using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200080E")]
internal struct AddNotifyAchievementsUnlockedOptionsInternal : ISettable<AddNotifyAchievementsUnlockedOptions>, IDisposable
{
	[Token(Token = "0x4001681")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002199")]
	[Address(RVA = "0x1BC8760", Offset = "0x1BC4760", Length = "0xC")]
	public void Set(ref AddNotifyAchievementsUnlockedOptions other)
	{
	}

	[Token(Token = "0x600219A")]
	[Address(RVA = "0x1BCA09C", Offset = "0x1BC609C", Length = "0x4")]
	public void Dispose()
	{
	}
}
