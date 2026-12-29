using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004E0")]
internal struct UpdateLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateLobbyCallbackInfo>
{
	[Token(Token = "0x4000D75")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000D76")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D77")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170004DF")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001532")]
		[Address(RVA = "0x1B952A8", Offset = "0x1B912A8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001533")]
	[Address(RVA = "0x1B952B0", Offset = "0x1B912B0", Length = "0xC0")]
	public void Get(out UpdateLobbyCallbackInfo other)
	{
		other = default;
	}
}
