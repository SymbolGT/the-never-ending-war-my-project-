using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200049B")]
internal static class OnLeaveLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D1B")]
	private static OnLeaveLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004A5")]
	public static OnLeaveLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x600142E")]
		[Address(RVA = "0x1B8AC08", Offset = "0x1B86C08", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyCallbackInternal))]
	[Token(Token = "0x600142F")]
	[Address(RVA = "0x1B90DF8", Offset = "0x1B8CDF8", Length = "0xB4")]
	public static void EntryPoint(ref LeaveLobbyCallbackInfoInternal data)
	{
	}
}
