using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FA")]
internal static class OnRedeemEntitlementsCallbackInternalImplementation
{
	[Token(Token = "0x400106D")]
	private static OnRedeemEntitlementsCallbackInternal s_Delegate;

	[Token(Token = "0x17000608")]
	public static OnRedeemEntitlementsCallbackInternal Delegate
	{
		[Token(Token = "0x600195C")]
		[Address(RVA = "0x1BA5038", Offset = "0x1BA1038", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRedeemEntitlementsCallbackInternal))]
	[Token(Token = "0x600195D")]
	[Address(RVA = "0x1BA7694", Offset = "0x1BA3694", Length = "0xB0")]
	public static void EntryPoint(ref RedeemEntitlementsCallbackInfoInternal data)
	{
	}
}
