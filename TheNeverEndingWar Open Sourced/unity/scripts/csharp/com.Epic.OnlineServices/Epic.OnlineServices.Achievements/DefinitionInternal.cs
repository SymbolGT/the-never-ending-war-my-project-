using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000822")]
internal struct DefinitionInternal : IGettable<Definition>
{
	[Token(Token = "0x40016B2")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016B3")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016B4")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x40016B5")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_Description;

	[Token(Token = "0x40016B6")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LockedDisplayName;

	[Token(Token = "0x40016B7")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LockedDescription;

	[Token(Token = "0x40016B8")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_HiddenDescription;

	[Token(Token = "0x40016B9")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_CompletionDescription;

	[Token(Token = "0x40016BA")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_UnlockedIconId;

	[Token(Token = "0x40016BB")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_LockedIconId;

	[Token(Token = "0x40016BC")]
	[FieldOffset(Offset = "0x50")]
	private int m_IsHidden;

	[Token(Token = "0x40016BD")]
	[FieldOffset(Offset = "0x54")]
	private int m_StatThresholdsCount;

	[Token(Token = "0x40016BE")]
	[FieldOffset(Offset = "0x58")]
	private IntPtr m_StatThresholds;

	[Token(Token = "0x60021DF")]
	[Address(RVA = "0x1BCA47C", Offset = "0x1BC647C", Length = "0x20C")]
	public void Get(out Definition other)
	{
		other = default;
	}
}
