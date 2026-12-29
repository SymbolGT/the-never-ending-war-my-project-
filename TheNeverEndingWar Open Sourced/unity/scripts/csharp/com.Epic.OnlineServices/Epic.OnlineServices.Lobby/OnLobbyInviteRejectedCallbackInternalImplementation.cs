using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004AA")]
internal static class OnLobbyInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4000D20")]
	private static OnLobbyInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AA")]
	public static OnLobbyInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001460")]
		[Address(RVA = "0x1B887A0", Offset = "0x1B847A0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteRejectedCallbackInternal))]
	[Token(Token = "0x6001461")]
	[Address(RVA = "0x1B92114", Offset = "0x1B8E114", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteRejectedCallbackInfoInternal data)
	{
	}
}
