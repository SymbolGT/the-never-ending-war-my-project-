using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A7")]
internal static class OnLobbyInviteReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1F")]
	private static OnLobbyInviteReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A9")]
	public static OnLobbyInviteReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001456")]
		[Address(RVA = "0x1B88564", Offset = "0x1B84564", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteReceivedCallbackInternal))]
	[Token(Token = "0x6001457")]
	[Address(RVA = "0x1B91D44", Offset = "0x1B8DD44", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteReceivedCallbackInfoInternal data)
	{
	}
}
