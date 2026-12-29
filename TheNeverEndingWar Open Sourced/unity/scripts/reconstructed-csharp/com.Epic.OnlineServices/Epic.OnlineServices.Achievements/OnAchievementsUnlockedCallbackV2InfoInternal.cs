using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000834")]
internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>
{
	[Token(Token = "0x40016E9")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40016EA")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016EB")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_AchievementId;

	[Token(Token = "0x40016EC")]
	[FieldOffset(Offset = "0x18")]
	private long m_UnlockTime;

	[Token(Token = "0x17000885")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002227")]
		[Address(RVA = "0x1BCB330", Offset = "0x1BC7330", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6002228")]
	[Address(RVA = "0x1BCB338", Offset = "0x1BC7338", Length = "0x118")]
	public unsafe void Get(out OnAchievementsUnlockedCallbackV2Info other)
	{
		other.ClientData__BackingField = null;
		other.AchievementId__BackingField = null;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		Helper.Get(m_AchievementId, out Utf8String to2);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_UnlockTime, out DateTimeOffset? _);
		_ = 0;
	}
}
