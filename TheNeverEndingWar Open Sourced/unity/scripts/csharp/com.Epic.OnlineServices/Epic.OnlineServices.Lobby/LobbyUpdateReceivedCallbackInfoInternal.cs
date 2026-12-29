using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047E")]
internal struct LobbyUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000D06")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000D07")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LobbyId;

	[Token(Token = "0x17000497")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60013C8")]
		[Address(RVA = "0x1B8EA24", Offset = "0x1B8AA24", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60013C9")]
	[Address(RVA = "0x1B8EA2C", Offset = "0x1B8AA2C", Length = "0xB4")]
	public void Get(out LobbyUpdateReceivedCallbackInfo other)
	{
		other = default;
	}
}
