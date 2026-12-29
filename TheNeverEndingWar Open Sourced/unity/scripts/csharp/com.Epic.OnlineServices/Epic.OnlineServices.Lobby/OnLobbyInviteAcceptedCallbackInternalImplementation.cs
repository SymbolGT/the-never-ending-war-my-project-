using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A4")]
internal static class OnLobbyInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1E")]
	private static OnLobbyInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A8")]
	public static OnLobbyInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x600144C")]
		[Address(RVA = "0x1B88328", Offset = "0x1B84328", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteAcceptedCallbackInternal))]
	[Token(Token = "0x600144D")]
	[Address(RVA = "0x1B91974", Offset = "0x1B8D974", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteAcceptedCallbackInfoInternal data)
	{
	}
}
