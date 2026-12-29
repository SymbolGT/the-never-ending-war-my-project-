using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000816")]
internal struct CopyAchievementDefinitionV2ByAchievementIdOptionsInternal : ISettable<CopyAchievementDefinitionV2ByAchievementIdOptions>, IDisposable
{
	[Token(Token = "0x400168A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400168B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x60021A7")]
	[Address(RVA = "0x1BC8DA4", Offset = "0x1BC4DA4", Length = "0x7C")]
	public void Set(ref CopyAchievementDefinitionV2ByAchievementIdOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set(other.AchievementId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyAchievementDefinitionV2ByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x60021A8")]
	[Address(RVA = "0x1BCA130", Offset = "0x1BC6130", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyAchievementDefinitionV2ByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
