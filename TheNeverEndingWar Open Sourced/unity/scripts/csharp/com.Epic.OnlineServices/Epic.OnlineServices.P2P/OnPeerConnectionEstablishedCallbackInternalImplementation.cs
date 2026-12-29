using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000883")]
internal static class OnPeerConnectionEstablishedCallbackInternalImplementation
{
	[Token(Token = "0x40017D4")]
	private static OnPeerConnectionEstablishedCallbackInternal s_Delegate;

	[Token(Token = "0x170008DA")]
	public static OnPeerConnectionEstablishedCallbackInternal Delegate
	{
		[Token(Token = "0x6002351")]
		[Address(RVA = "0x1BCDA10", Offset = "0x1BC9A10", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionEstablishedCallbackInternal))]
	[Token(Token = "0x6002352")]
	[Address(RVA = "0x1BD0DE8", Offset = "0x1BCCDE8", Length = "0xB4")]
	public static void EntryPoint(ref OnPeerConnectionEstablishedInfoInternal data)
	{
	}
}
