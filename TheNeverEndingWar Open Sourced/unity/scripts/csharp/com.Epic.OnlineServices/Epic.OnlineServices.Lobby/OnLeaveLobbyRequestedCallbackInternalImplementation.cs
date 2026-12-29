using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200049E")]
internal static class OnLeaveLobbyRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1C")]
	private static OnLeaveLobbyRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A6")]
	public static OnLeaveLobbyRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6001438")]
		[Address(RVA = "0x1B880EC", Offset = "0x1B840EC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyRequestedCallbackInternal))]
	[Token(Token = "0x6001439")]
	[Address(RVA = "0x1B911CC", Offset = "0x1B8D1CC", Length = "0xB4")]
	public static void EntryPoint(ref LeaveLobbyRequestedCallbackInfoInternal data)
	{
	}
}
