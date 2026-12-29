using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200083E")]
internal struct OnQueryPlayerAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryPlayerAchievementsCompleteCallbackInfo>
{
	[Token(Token = "0x40016F7")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40016F8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40016F9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x40016FA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x1700088F")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600224F")]
		[Address(RVA = "0x1BCBD34", Offset = "0x1BC7D34", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6002250")]
	[Address(RVA = "0x1BCBD3C", Offset = "0x1BC7D3C", Length = "0xF4")]
	public void Get(out OnQueryPlayerAchievementsCompleteCallbackInfo other)
	{
		other = default;
	}
}
