using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000812")]
internal struct CopyAchievementDefinitionByAchievementIdOptionsInternal : ISettable<CopyAchievementDefinitionByAchievementIdOptions>, IDisposable
{
	[Token(Token = "0x4001684")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001685")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x600219F")]
	[Address(RVA = "0x1BC8B4C", Offset = "0x1BC4B4C", Length = "0x7C")]
	public void Set(ref CopyAchievementDefinitionByAchievementIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.AchievementId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyAchievementDefinitionByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x60021A0")]
	[Address(RVA = "0x1BCA0B4", Offset = "0x1BC60B4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyAchievementDefinitionByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
