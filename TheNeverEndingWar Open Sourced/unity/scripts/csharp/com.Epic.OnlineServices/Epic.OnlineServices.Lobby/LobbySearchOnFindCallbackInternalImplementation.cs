using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000472")]
internal static class LobbySearchOnFindCallbackInternalImplementation
{
	[Token(Token = "0x4000CF0")]
	private static LobbySearchOnFindCallbackInternal s_Delegate;

	[Token(Token = "0x1700048D")]
	public static LobbySearchOnFindCallbackInternal Delegate
	{
		[Token(Token = "0x60013A8")]
		[Address(RVA = "0x1B8DC0C", Offset = "0x1B89C0C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(LobbySearchOnFindCallbackInternal))]
	[Token(Token = "0x60013A9")]
	[Address(RVA = "0x1B8E754", Offset = "0x1B8A754", Length = "0xAC")]
	public static void EntryPoint(ref LobbySearchFindCallbackInfoInternal data)
	{
	}
}
