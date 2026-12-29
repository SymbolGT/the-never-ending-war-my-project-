using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000486")]
internal static class OnDestroyLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D14")]
	private static OnDestroyLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x1700049E")]
	public static OnDestroyLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60013E8")]
		[Address(RVA = "0x1B89AA8", Offset = "0x1B85AA8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDestroyLobbyCallbackInternal))]
	[Token(Token = "0x60013E9")]
	[Address(RVA = "0x1B8F330", Offset = "0x1B8B330", Length = "0xB4")]
	public static void EntryPoint(ref DestroyLobbyCallbackInfoInternal data)
	{
	}
}
