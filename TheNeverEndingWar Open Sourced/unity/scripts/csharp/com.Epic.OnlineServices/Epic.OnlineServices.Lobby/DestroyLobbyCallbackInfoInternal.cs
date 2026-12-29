using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FD")]
internal struct DestroyLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<DestroyLobbyCallbackInfo>
{
	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170003FF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60011C7")]
		[Address(RVA = "0x1B8501C", Offset = "0x1B8101C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60011C8")]
	[Address(RVA = "0x1B85024", Offset = "0x1B81024", Length = "0xC0")]
	public void Get(out DestroyLobbyCallbackInfo other)
	{
		other = default;
	}
}
