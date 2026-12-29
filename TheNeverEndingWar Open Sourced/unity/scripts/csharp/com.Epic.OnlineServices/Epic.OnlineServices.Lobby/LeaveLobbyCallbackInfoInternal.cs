using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000421")]
internal struct LeaveLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveLobbyCallbackInfo>
{
	[Token(Token = "0x4000BE0")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000BE1")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000BE2")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x1700043D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001267")]
		[Address(RVA = "0x1B86634", Offset = "0x1B82634", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001268")]
	[Address(RVA = "0x1B8663C", Offset = "0x1B8263C", Length = "0xC0")]
	public void Get(out LeaveLobbyCallbackInfo other)
	{
		other = default;
	}
}
