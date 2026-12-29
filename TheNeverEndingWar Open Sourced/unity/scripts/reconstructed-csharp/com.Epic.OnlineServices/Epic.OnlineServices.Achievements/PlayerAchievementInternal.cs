using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000845")]
internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>
{
	[Token(Token = "0x400170C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400170D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x400170E")]
	[FieldOffset(Offset = "0x10")]
	private double m_Progress;

	[Token(Token = "0x400170F")]
	[FieldOffset(Offset = "0x18")]
	private long m_UnlockTime;

	[Token(Token = "0x4001710")]
	[FieldOffset(Offset = "0x20")]
	private int m_StatInfoCount;

	[Token(Token = "0x4001711")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_StatInfo;

	[Token(Token = "0x4001712")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4001713")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_Description;

	[Token(Token = "0x4001714")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_IconURL;

	[Token(Token = "0x4001715")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_FlavorText;

	[Token(Token = "0x6002277")]
	[Address(RVA = "0x1BCC3E4", Offset = "0x1BC83E4", Length = "0x194")]
	public unsafe void Get(out PlayerAchievement other)
	{
		other.AchievementId__BackingField = null;
		other.UnlockTime__BackingField = (DateTimeOffset?)(object)0;
		_ = 0;
		other.DisplayName__BackingField = null;
		other.IconURL__BackingField = null;
		// not recovered: Unmanaged memory load: [3CE0AF0]
		object obj = 0;
		Helper.Get(m_AchievementId, out Utf8String to);
		other.AchievementId__BackingField = to;
		// not recovered: Method not found @1833880
		other.Progress__BackingField = m_Progress;
		Helper.Get(m_UnlockTime, out DateTimeOffset? to2);
		other.UnlockTime__BackingField = to2;
		_ = 0;
		Helper.Get<PlayerStatInfoInternal, PlayerStatInfo>(m_StatInfo, out var to3, m_StatInfoCount, isArrayItemAllocated: false);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj2 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_DisplayName, out Utf8String to4);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		obj3 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_Description, out Utf8String to5);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj4 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_IconURL, out Utf8String to6);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		obj5 = to6;
		// not recovered: Method not found @1833880
		Helper.Get(m_FlavorText, out Utf8String to7);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 72));
		obj6 = to7;
		// not recovered: Method not found @1833880
	}
}
