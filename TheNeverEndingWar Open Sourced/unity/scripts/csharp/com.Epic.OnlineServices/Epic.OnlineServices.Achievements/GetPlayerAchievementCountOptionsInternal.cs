using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000828")]
internal struct GetPlayerAchievementCountOptionsInternal : ISettable<GetPlayerAchievementCountOptions>, IDisposable
{
	[Token(Token = "0x40016D7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016D8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x60021F9")]
	[Address(RVA = "0x1BC962C", Offset = "0x1BC562C", Length = "0x7C")]
	public void Set(ref GetPlayerAchievementCountOptions other)
	{
	}

	[Token(Token = "0x60021FA")]
	[Address(RVA = "0x1BCA924", Offset = "0x1BC6924", Length = "0x58")]
	public void Dispose()
	{
	}
}
