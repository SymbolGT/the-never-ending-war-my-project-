using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044C")]
internal struct LobbyInviteRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteRejectedCallbackInfo>
{
	[Token(Token = "0x4000CA4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000CA5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_InviteId;

	[Token(Token = "0x4000CA6")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000CA7")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000CA8")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000473")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001337")]
		[Address(RVA = "0x1B8C878", Offset = "0x1B88878", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001338")]
	[Address(RVA = "0x1B8C880", Offset = "0x1B88880", Length = "0x134")]
	public void Get(out LobbyInviteRejectedCallbackInfo other)
	{
		other = default;
	}
}
