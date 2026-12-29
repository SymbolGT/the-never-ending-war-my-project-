using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000879")]
internal static class OnIncomingConnectionRequestCallbackInternalImplementation
{
	[Token(Token = "0x40017BE")]
	private static OnIncomingConnectionRequestCallbackInternal s_Delegate;

	[Token(Token = "0x170008CC")]
	public static OnIncomingConnectionRequestCallbackInternal Delegate
	{
		[Token(Token = "0x6002321")]
		[Address(RVA = "0x1BCE030", Offset = "0x1BCA030", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
	[Token(Token = "0x6002322")]
	[Address(RVA = "0x1BD0314", Offset = "0x1BCC314", Length = "0xB4")]
	public static void EntryPoint(ref OnIncomingConnectionRequestInfoInternal data)
	{
	}
}
