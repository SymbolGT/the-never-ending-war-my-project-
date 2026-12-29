using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200048C")]
internal static class OnJoinLobbyAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000D16")]
	private static OnJoinLobbyAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A0")]
	public static OnJoinLobbyAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x60013FC")]
		[Address(RVA = "0x1B87EB0", Offset = "0x1B83EB0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyAcceptedCallbackInternal))]
	[Token(Token = "0x60013FD")]
	[Address(RVA = "0x1B8FAD4", Offset = "0x1B8BAD4", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyAcceptedCallbackInfoInternal data)
	{
	}
}
