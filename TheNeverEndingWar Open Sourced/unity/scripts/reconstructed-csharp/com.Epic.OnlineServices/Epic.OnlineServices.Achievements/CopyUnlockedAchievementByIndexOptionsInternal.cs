using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000820")]
internal struct CopyUnlockedAchievementByIndexOptionsInternal : ISettable<CopyUnlockedAchievementByIndexOptions>, IDisposable
{
	[Token(Token = "0x40016A4")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40016A5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016A6")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AchievementIndex;

	[Token(Token = "0x60021C7")]
	[Address(RVA = "0x1BC9474", Offset = "0x1BC5474", Length = "0x88")]
	public void Set(ref CopyUnlockedAchievementByIndexOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.UserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		m_AchievementIndex = other.AchievementIndex__BackingField;
	}

	[Token(Token = "0x60021C8")]
	[Address(RVA = "0x1BCA374", Offset = "0x1BC6374", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<CopyUnlockedAchievementByIndexOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
