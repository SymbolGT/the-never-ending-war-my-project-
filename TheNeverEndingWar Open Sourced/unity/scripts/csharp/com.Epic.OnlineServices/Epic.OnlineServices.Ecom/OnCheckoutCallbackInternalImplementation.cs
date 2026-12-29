using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E5")]
internal static class OnCheckoutCallbackInternalImplementation
{
	[Token(Token = "0x4001066")]
	private static OnCheckoutCallbackInternal s_Delegate;

	[Token(Token = "0x17000601")]
	public static OnCheckoutCallbackInternal Delegate
	{
		[Token(Token = "0x6001916")]
		[Address(RVA = "0x1BA2484", Offset = "0x1B9E484", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCheckoutCallbackInternal))]
	[Token(Token = "0x6001917")]
	[Address(RVA = "0x1BA5BD8", Offset = "0x1BA1BD8", Length = "0xB4")]
	public static void EntryPoint(ref CheckoutCallbackInfoInternal data)
	{
	}
}
