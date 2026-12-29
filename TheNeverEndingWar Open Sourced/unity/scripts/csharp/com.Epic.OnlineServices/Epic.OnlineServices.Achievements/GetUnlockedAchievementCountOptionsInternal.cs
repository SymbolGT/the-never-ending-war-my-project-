using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082A")]
internal struct GetUnlockedAchievementCountOptionsInternal : ISettable<GetUnlockedAchievementCountOptions>, IDisposable
{
	[Token(Token = "0x40016DA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016DB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x60021FD")]
	[Address(RVA = "0x1BC9744", Offset = "0x1BC5744", Length = "0x7C")]
	public void Set(ref GetUnlockedAchievementCountOptions other)
	{
	}

	[Token(Token = "0x60021FE")]
	[Address(RVA = "0x1BCA98C", Offset = "0x1BC698C", Length = "0x58")]
	public void Dispose()
	{
	}
}
