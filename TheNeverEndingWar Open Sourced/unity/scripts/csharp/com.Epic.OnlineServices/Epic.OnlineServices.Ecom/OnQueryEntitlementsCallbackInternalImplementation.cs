using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005EB")]
internal static class OnQueryEntitlementsCallbackInternalImplementation
{
	[Token(Token = "0x4001068")]
	private static OnQueryEntitlementsCallbackInternal s_Delegate;

	[Token(Token = "0x17000603")]
	public static OnQueryEntitlementsCallbackInternal Delegate
	{
		[Token(Token = "0x600192A")]
		[Address(RVA = "0x1BA422C", Offset = "0x1BA022C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementsCallbackInternal))]
	[Token(Token = "0x600192B")]
	[Address(RVA = "0x1BA637C", Offset = "0x1BA237C", Length = "0xB4")]
	public static void EntryPoint(ref QueryEntitlementsCallbackInfoInternal data)
	{
	}
}
