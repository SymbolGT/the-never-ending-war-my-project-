using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000588")]
internal struct OnFriendsUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnFriendsUpdateInfo>
{
	[Token(Token = "0x4000EFE")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EFF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000F00")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000F01")]
	[FieldOffset(Offset = "0x18")]
	private FriendsStatus m_PreviousStatus;

	[Token(Token = "0x4000F02")]
	[FieldOffset(Offset = "0x1C")]
	private FriendsStatus m_CurrentStatus;

	[Token(Token = "0x1700057D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001784")]
		[Address(RVA = "0x1B9F6E8", Offset = "0x1B9B6E8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001785")]
	[Address(RVA = "0x1B9F6F0", Offset = "0x1B9B6F0", Length = "0xFC")]
	public void Get(out OnFriendsUpdateInfo other)
	{
		other = default;
	}
}
