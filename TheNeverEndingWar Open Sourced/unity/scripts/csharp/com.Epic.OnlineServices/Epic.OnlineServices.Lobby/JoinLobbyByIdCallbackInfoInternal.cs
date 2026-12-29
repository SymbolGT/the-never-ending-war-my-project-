using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000411")]
internal struct JoinLobbyByIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyByIdCallbackInfo>
{
	[Token(Token = "0x4000BA0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BA1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BA2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x1700041B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001213")]
		[Address(RVA = "0x1B85B3C", Offset = "0x1B81B3C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001214")]
	[Address(RVA = "0x1B85B44", Offset = "0x1B81B44", Length = "0xC0")]
	public void Get(out JoinLobbyByIdCallbackInfo other)
	{
		other = default;
	}
}
