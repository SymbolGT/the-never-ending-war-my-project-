using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000888")]
internal static class OnPeerConnectionInterruptedCallbackInternalImplementation
{
	[Token(Token = "0x40017E1")]
	private static OnPeerConnectionInterruptedCallbackInternal s_Delegate;

	[Token(Token = "0x170008E2")]
	public static OnPeerConnectionInterruptedCallbackInternal Delegate
	{
		[Token(Token = "0x600236B")]
		[Address(RVA = "0x1BCDD20", Offset = "0x1BC9D20", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionInterruptedCallbackInternal))]
	[Token(Token = "0x600236C")]
	[Address(RVA = "0x1BD13B4", Offset = "0x1BCD3B4", Length = "0xB4")]
	public static void EntryPoint(ref OnPeerConnectionInterruptedInfoInternal data)
	{
	}
}
