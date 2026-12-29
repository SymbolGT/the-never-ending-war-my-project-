using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000843")]
internal struct OnUnlockAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnlockAchievementsCompleteCallbackInfo>
{
	[Token(Token = "0x4001700")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001701")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001702")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UserId;

	[Token(Token = "0x4001703")]
	[FieldOffset(Offset = "0x18")]
	private uint m_AchievementsCount;

	[Token(Token = "0x17000895")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6002265")]
		[Address(RVA = "0x1BCC268", Offset = "0x1BC8268", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6002266")]
	[Address(RVA = "0x1BCC270", Offset = "0x1BC8270", Length = "0xDC")]
	public unsafe void Get(out OnUnlockAchievementsCompleteCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.UserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		_ = m_AchievementsCount;
	}
}
