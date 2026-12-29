using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B3")]
internal static class OnLobbyUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D23")]
	private static OnLobbyUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AD")]
	public static OnLobbyUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x600147E")]
		[Address(RVA = "0x1B88E54", Offset = "0x1B84E54", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyUpdateReceivedCallbackInternal))]
	[Token(Token = "0x600147F")]
	[Address(RVA = "0x1B92C88", Offset = "0x1B8EC88", Length = "0xAC")]
	public static void EntryPoint(ref LobbyUpdateReceivedCallbackInfoInternal data)
	{
	}
}
