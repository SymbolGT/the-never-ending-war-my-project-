using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005EE")]
internal static class OnQueryOffersCallbackInternalImplementation
{
	[Token(Token = "0x4001069")]
	private static OnQueryOffersCallbackInternal s_Delegate;

	[Token(Token = "0x17000604")]
	public static OnQueryOffersCallbackInternal Delegate
	{
		[Token(Token = "0x6001934")]
		[Address(RVA = "0x1BA44F0", Offset = "0x1BA04F0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOffersCallbackInternal))]
	[Token(Token = "0x6001935")]
	[Address(RVA = "0x1BA6750", Offset = "0x1BA2750", Length = "0xB4")]
	public static void EntryPoint(ref QueryOffersCallbackInfoInternal data)
	{
	}
}
