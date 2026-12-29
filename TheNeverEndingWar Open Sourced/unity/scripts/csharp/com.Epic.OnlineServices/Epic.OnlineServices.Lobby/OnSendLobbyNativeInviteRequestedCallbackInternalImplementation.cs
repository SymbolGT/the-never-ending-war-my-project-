using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C5")]
internal static class OnSendLobbyNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000D29")]
	private static OnSendLobbyNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x170004B3")]
	public static OnSendLobbyNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x60014BA")]
		[Address(RVA = "0x1B892E0", Offset = "0x1B852E0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendLobbyNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x60014BB")]
	[Address(RVA = "0x1B94374", Offset = "0x1B90374", Length = "0xB4")]
	public static void EntryPoint(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data)
	{
	}
}
