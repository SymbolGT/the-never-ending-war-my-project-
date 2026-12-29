using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C8")]
internal static class OnUpdateLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D2A")]
	private static OnUpdateLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004B4")]
	public static OnUpdateLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60014C4")]
		[Address(RVA = "0x1B8C1E4", Offset = "0x1B881E4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateLobbyCallbackInternal))]
	[Token(Token = "0x60014C5")]
	[Address(RVA = "0x1B94748", Offset = "0x1B90748", Length = "0xB4")]
	public static void EntryPoint(ref UpdateLobbyCallbackInfoInternal data)
	{
	}
}
