using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000892")]
internal static class OnRemoteConnectionClosedCallbackInternalImplementation
{
	[Token(Token = "0x40017F1")]
	private static OnRemoteConnectionClosedCallbackInternal s_Delegate;

	[Token(Token = "0x170008ED")]
	public static OnRemoteConnectionClosedCallbackInternal Delegate
	{
		[Token(Token = "0x6002395")]
		[Address(RVA = "0x1BCD700", Offset = "0x1BC9700", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRemoteConnectionClosedCallbackInternal))]
	[Token(Token = "0x6002396")]
	[Address(RVA = "0x1BD1E20", Offset = "0x1BCDE20", Length = "0xB4")]
	public static void EntryPoint(ref OnRemoteConnectionClosedInfoInternal data)
	{
	}
}
