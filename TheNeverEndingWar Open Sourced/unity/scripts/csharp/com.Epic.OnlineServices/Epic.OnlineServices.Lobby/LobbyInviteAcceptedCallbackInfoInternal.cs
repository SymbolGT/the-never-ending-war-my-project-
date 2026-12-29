using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000448")]
internal struct LobbyInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteAcceptedCallbackInfo>
{
	[Token(Token = "0x4000C92")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000C93")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x4000C94")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000C95")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000C96")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000468")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600131D")]
		[Address(RVA = "0x1B8C574", Offset = "0x1B88574", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600131E")]
	[Address(RVA = "0x1B8C57C", Offset = "0x1B8857C", Length = "0x134")]
	public void Get(out LobbyInviteAcceptedCallbackInfo other)
	{
		other = default;
	}
}
