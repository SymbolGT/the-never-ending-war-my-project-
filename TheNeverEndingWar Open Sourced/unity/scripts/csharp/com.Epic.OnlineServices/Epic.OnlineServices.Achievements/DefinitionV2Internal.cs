using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000824")]
internal struct DefinitionV2Internal : IGettable<DefinitionV2>
{
	[Token(Token = "0x40016C9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016CA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016CB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UnlockedDisplayName;

	[Token(Token = "0x40016CC")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_UnlockedDescription;

	[Token(Token = "0x40016CD")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LockedDisplayName;

	[Token(Token = "0x40016CE")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LockedDescription;

	[Token(Token = "0x40016CF")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_FlavorText;

	[Token(Token = "0x40016D0")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_UnlockedIconURL;

	[Token(Token = "0x40016D1")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_LockedIconURL;

	[Token(Token = "0x40016D2")]
	[FieldOffset(Offset = "0x48")]
	private int m_IsHidden;

	[Token(Token = "0x40016D3")]
	[FieldOffset(Offset = "0x4C")]
	private uint m_StatThresholdsCount;

	[Token(Token = "0x40016D4")]
	[FieldOffset(Offset = "0x50")]
	private IntPtr m_StatThresholds;

	[Token(Token = "0x60021F4")]
	[Address(RVA = "0x1BCA728", Offset = "0x1BC6728", Length = "0x1E8")]
	public void Get(out DefinitionV2 other)
	{
		other = default;
	}
}
