using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200052C")]
internal static class OnQueryAgeGateCallbackInternalImplementation
{
	[Token(Token = "0x4000E2A")]
	private static OnQueryAgeGateCallbackInternal s_Delegate;

	[Token(Token = "0x17000520")]
	public static OnQueryAgeGateCallbackInternal Delegate
	{
		[Token(Token = "0x6001631")]
		[Address(RVA = "0x1B98CB4", Offset = "0x1B94CB4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryAgeGateCallbackInternal))]
	[Token(Token = "0x6001632")]
	[Address(RVA = "0x1B99D38", Offset = "0x1B95D38", Length = "0xB0")]
	public static void EntryPoint(ref QueryAgeGateCallbackInfoInternal data)
	{
	}
}
