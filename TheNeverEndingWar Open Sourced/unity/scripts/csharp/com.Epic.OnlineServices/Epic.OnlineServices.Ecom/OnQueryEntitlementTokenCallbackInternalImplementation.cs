using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E8")]
internal static class OnQueryEntitlementTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001067")]
	private static OnQueryEntitlementTokenCallbackInternal s_Delegate;

	[Token(Token = "0x17000602")]
	public static OnQueryEntitlementTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001920")]
		[Address(RVA = "0x1BA3F40", Offset = "0x1B9FF40", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementTokenCallbackInternal))]
	[Token(Token = "0x6001921")]
	[Address(RVA = "0x1BA5FAC", Offset = "0x1BA1FAC", Length = "0xB0")]
	public static void EntryPoint(ref QueryEntitlementTokenCallbackInfoInternal data)
	{
	}
}
