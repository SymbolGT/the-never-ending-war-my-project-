using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DE")]
internal struct SendLobbyNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendLobbyNativeInviteRequestedCallbackInfo>
{
	[Token(Token = "0x4000D6C")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D6D")]
	[FieldOffset(Offset = "0x8")]
	private ulong m_UiEventId;

	[Token(Token = "0x4000D6E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000D6F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetNativeAccountType;

	[Token(Token = "0x4000D70")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_TargetUserNativeAccountId;

	[Token(Token = "0x4000D71")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170004DB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001528")]
		[Address(RVA = "0x1B9510C", Offset = "0x1B9110C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001529")]
	[Address(RVA = "0x1B95114", Offset = "0x1B91114", Length = "0x13C")]
	public void Get(out SendLobbyNativeInviteRequestedCallbackInfo other)
	{
		other = default;
	}
}
