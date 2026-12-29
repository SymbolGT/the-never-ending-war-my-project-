using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002266")]
	[Address(RVA = "0x1BCC270", Offset = "0x1BC8270", Length = "0xDC")]
	public void Get(out OnUnlockAchievementsCompleteCallbackInfo other)
	{
		other = default;
	}
}
