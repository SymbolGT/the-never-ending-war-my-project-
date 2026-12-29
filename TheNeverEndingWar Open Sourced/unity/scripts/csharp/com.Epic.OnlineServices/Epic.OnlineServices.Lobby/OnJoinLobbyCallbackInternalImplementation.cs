using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000492")]
internal static class OnJoinLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D18")]
	private static OnJoinLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004A2")]
	public static OnJoinLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x6001410")]
		[Address(RVA = "0x1B8A330", Offset = "0x1B86330", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyCallbackInternal))]
	[Token(Token = "0x6001411")]
	[Address(RVA = "0x1B9027C", Offset = "0x1B8C27C", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyCallbackInfoInternal data)
	{
	}
}
