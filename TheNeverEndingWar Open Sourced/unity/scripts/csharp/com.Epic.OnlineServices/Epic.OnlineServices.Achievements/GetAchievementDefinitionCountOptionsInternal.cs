using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000826")]
internal struct GetAchievementDefinitionCountOptionsInternal : ISettable<GetAchievementDefinitionCountOptions>, IDisposable
{
	[Token(Token = "0x40016D5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60021F5")]
	[Address(RVA = "0x1BC9584", Offset = "0x1BC5584", Length = "0xC")]
	public void Set(ref GetAchievementDefinitionCountOptions other)
	{
	}

	[Token(Token = "0x60021F6")]
	[Address(RVA = "0x1BCA910", Offset = "0x1BC6910", Length = "0x4")]
	public void Dispose()
	{
	}
}
