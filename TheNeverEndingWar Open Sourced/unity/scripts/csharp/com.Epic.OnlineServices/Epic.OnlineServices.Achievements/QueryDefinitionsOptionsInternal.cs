using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000849")]
internal struct QueryDefinitionsOptionsInternal : ISettable<QueryDefinitionsOptions>, IDisposable
{
	[Token(Token = "0x4001720")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001721")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001722")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EpicUserId_DEPRECATED;

	[Token(Token = "0x4001723")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_HiddenAchievementIds_DEPRECATED;

	[Token(Token = "0x4001724")]
	[FieldOffset(Offset = "0x20")]
	private uint m_HiddenAchievementsCount_DEPRECATED;

	[Token(Token = "0x6002285")]
	[Address(RVA = "0x1BC9944", Offset = "0x1BC5944", Length = "0xA4")]
	public void Set(ref QueryDefinitionsOptions other)
	{
	}

	[Token(Token = "0x6002286")]
	[Address(RVA = "0x1BCC670", Offset = "0x1BC8670", Length = "0x70")]
	public void Dispose()
	{
	}
}
