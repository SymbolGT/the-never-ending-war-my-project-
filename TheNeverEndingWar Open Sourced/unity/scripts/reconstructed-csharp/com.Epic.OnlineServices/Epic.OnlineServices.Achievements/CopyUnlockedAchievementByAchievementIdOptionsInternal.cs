using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200081E")]
internal struct CopyUnlockedAchievementByAchievementIdOptionsInternal : ISettable<CopyUnlockedAchievementByAchievementIdOptions>, IDisposable
{
	[Token(Token = "0x400169F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016A0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016A1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x60021C1")]
	[Address(RVA = "0x1BC9300", Offset = "0x1BC5300", Length = "0x8C")]
	public void Set(ref CopyUnlockedAchievementByAchievementIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.UserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.AchievementId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}

	[Token(Token = "0x60021C2")]
	[Address(RVA = "0x1BCA2F0", Offset = "0x1BC62F0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByAchievementIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
