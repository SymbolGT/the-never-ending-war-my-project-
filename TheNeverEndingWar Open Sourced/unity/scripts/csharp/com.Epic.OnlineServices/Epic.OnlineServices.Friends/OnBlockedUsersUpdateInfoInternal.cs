using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000583")]
internal struct OnBlockedUsersUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnBlockedUsersUpdateInfo>
{
	[Token(Token = "0x4000EF4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000EF5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000EF6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000EF7")]
	[FieldOffset(Offset = "0x18")]
	private int m_Blocked;

	[Token(Token = "0x17000576")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600176C")]
		[Address(RVA = "0x1B9F1A8", Offset = "0x1B9B1A8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600176D")]
	[Address(RVA = "0x1B9F1B0", Offset = "0x1B9B1B0", Length = "0x108")]
	public void Get(out OnBlockedUsersUpdateInfo other)
	{
		other = default;
	}
}
