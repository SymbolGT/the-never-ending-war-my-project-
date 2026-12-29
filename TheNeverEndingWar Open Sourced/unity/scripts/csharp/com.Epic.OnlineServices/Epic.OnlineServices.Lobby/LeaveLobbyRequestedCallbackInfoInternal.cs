using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000425")]
internal struct LeaveLobbyRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveLobbyRequestedCallbackInfo>
{
	[Token(Token = "0x4000BEB")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BEC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000BED")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000443")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001277")]
		[Address(RVA = "0x1B8684C", Offset = "0x1B8284C", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001278")]
	[Address(RVA = "0x1B86854", Offset = "0x1B82854", Length = "0xEC")]
	public void Get(out LeaveLobbyRequestedCallbackInfo other)
	{
		other = default;
	}
}
