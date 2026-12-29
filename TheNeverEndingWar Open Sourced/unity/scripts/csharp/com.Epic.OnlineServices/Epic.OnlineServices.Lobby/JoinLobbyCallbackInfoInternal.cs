using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000415")]
internal struct JoinLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyCallbackInfo>
{
	[Token(Token = "0x4000BB3")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BB4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BB5")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000425")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600122B")]
		[Address(RVA = "0x1B85E38", Offset = "0x1B81E38", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600122C")]
	[Address(RVA = "0x1B85E40", Offset = "0x1B81E40", Length = "0xC0")]
	public void Get(out JoinLobbyCallbackInfo other)
	{
		other = default;
	}
}
