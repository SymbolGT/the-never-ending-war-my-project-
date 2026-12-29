using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084B")]
internal struct QueryPlayerAchievementsOptionsInternal : ISettable<QueryPlayerAchievementsOptions>, IDisposable
{
	[Token(Token = "0x4001727")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001728")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4001729")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x600228B")]
	[Address(RVA = "0x1BC9C20", Offset = "0x1BC5C20", Length = "0x8C")]
	public void Set(ref QueryPlayerAchievementsOptions other)
	{
	}

	[Token(Token = "0x600228C")]
	[Address(RVA = "0x1BCC700", Offset = "0x1BC8700", Length = "0x64")]
	public void Dispose()
	{
	}
}
