using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088D")]
internal static class OnQueryNATTypeCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40017EA")]
	private static OnQueryNATTypeCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170008E8")]
	public static OnQueryNATTypeCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002381")]
		[Address(RVA = "0x1BCE9FC", Offset = "0x1BCA9FC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryNATTypeCompleteCallbackInternal))]
	[Token(Token = "0x6002382")]
	[Address(RVA = "0x1BD1950", Offset = "0x1BCD950", Length = "0xB4")]
	public static void EntryPoint(ref OnQueryNATTypeCompleteInfoInternal data)
	{
	}
}
