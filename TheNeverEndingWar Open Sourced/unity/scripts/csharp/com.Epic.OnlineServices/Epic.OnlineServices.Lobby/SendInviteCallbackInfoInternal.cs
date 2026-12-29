using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DA")]
internal struct SendInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendInviteCallbackInfo>
{
	[Token(Token = "0x4000D5C")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000D5D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D5E")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170004D1")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001510")]
		[Address(RVA = "0x1B94F34", Offset = "0x1B90F34", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001511")]
	[Address(RVA = "0x1B94F3C", Offset = "0x1B90F3C", Length = "0xC0")]
	public void Get(out SendInviteCallbackInfo other)
	{
		other = default;
	}
}
