using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000483")]
internal static class OnCreateLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D13")]
	private static OnCreateLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x1700049D")]
	public static OnCreateLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60013DE")]
		[Address(RVA = "0x1B8979C", Offset = "0x1B8579C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateLobbyCallbackInternal))]
	[Token(Token = "0x60013DF")]
	[Address(RVA = "0x1B8EF5C", Offset = "0x1B8AF5C", Length = "0xB4")]
	public static void EntryPoint(ref CreateLobbyCallbackInfoInternal data)
	{
	}
}
