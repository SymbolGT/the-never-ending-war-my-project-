using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200048F")]
internal static class OnJoinLobbyByIdCallbackInternalImplementation
{
	[Token(Token = "0x4000D17")]
	private static OnJoinLobbyByIdCallbackInternal s_Delegate;

	[Token(Token = "0x170004A1")]
	public static OnJoinLobbyByIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001406")]
		[Address(RVA = "0x1B8A568", Offset = "0x1B86568", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyByIdCallbackInternal))]
	[Token(Token = "0x6001407")]
	[Address(RVA = "0x1B8FEA8", Offset = "0x1B8BEA8", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyByIdCallbackInfoInternal data)
	{
	}
}
