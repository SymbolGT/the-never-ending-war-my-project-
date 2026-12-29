using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B0")]
internal static class OnLobbyMemberUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D22")]
	private static OnLobbyMemberUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AC")]
	public static OnLobbyMemberUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001474")]
		[Address(RVA = "0x1B88C18", Offset = "0x1B84C18", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberUpdateReceivedCallbackInternal))]
	[Token(Token = "0x6001475")]
	[Address(RVA = "0x1B928B4", Offset = "0x1B8E8B4", Length = "0xB4")]
	public static void EntryPoint(ref LobbyMemberUpdateReceivedCallbackInfoInternal data)
	{
	}
}
