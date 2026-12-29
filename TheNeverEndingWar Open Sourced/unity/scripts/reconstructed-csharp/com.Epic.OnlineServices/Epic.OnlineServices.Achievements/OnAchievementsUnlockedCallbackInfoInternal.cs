using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082F")]
internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>
{
	[Token(Token = "0x40016E0")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40016E1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x40016E2")]
	[FieldOffset(Offset = "0x10")]
	private uint m_AchievementsCount;

	[Token(Token = "0x40016E3")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_AchievementIds;

	[Token(Token = "0x1700087F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002211")]
		[Address(RVA = "0x1BCADF8", Offset = "0x1BC6DF8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6002212")]
	[Address(RVA = "0x1BCAE00", Offset = "0x1BC6E00", Length = "0xF4")]
	public unsafe void Get(out OnAchievementsUnlockedCallbackInfo other)
	{
		other.UserId__BackingField = null;
		other.AchievementIds__BackingField = null;
		other.ClientData__BackingField = null;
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
		Helper.Get(m_AchievementIds, out var to2, m_AchievementsCount, isArrayItemAllocated: true);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj4 = to2;
		// not recovered: Method not found @1833880
	}
}
