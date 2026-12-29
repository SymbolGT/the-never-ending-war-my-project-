using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044A")]
internal struct LobbyInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteReceivedCallbackInfo>
{
	[Token(Token = "0x4000C9B")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000C9C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x4000C9D")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000C9E")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x1700046D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001329")]
		[Address(RVA = "0x1B8C700", Offset = "0x1B88700", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600132A")]
	[Address(RVA = "0x1B8C708", Offset = "0x1B88708", Length = "0x110")]
	public void Get(out LobbyInviteReceivedCallbackInfo other)
	{
		other = default;
	}
}
