using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004AD")]
internal static class OnLobbyMemberStatusReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D21")]
	private static OnLobbyMemberStatusReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AB")]
	public static OnLobbyMemberStatusReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x600146A")]
		[Address(RVA = "0x1B889DC", Offset = "0x1B849DC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberStatusReceivedCallbackInternal))]
	[Token(Token = "0x600146B")]
	[Address(RVA = "0x1B924E4", Offset = "0x1B8E4E4", Length = "0xB0")]
	public static void EntryPoint(ref LobbyMemberStatusReceivedCallbackInfoInternal data)
	{
	}
}
