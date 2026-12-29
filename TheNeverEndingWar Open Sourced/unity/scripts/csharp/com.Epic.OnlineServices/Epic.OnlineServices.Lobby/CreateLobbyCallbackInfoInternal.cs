using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F7")]
internal struct CreateLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateLobbyCallbackInfo>
{
	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x170003EB")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001199")]
		[Address(RVA = "0x1B84BB4", Offset = "0x1B80BB4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x600119A")]
	[Address(RVA = "0x1B84BBC", Offset = "0x1B80BBC", Length = "0xC0")]
	public void Get(out CreateLobbyCallbackInfo other)
	{
		other = default;
	}
}
