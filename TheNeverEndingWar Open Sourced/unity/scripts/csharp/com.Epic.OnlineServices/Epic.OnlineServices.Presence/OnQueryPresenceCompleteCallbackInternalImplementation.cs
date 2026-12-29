using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200032F")]
internal static class OnQueryPresenceCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000936")]
	private static OnQueryPresenceCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000327")]
	public static OnQueryPresenceCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x1B785A4", Offset = "0x1B745A4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryPresenceCompleteCallbackInternal))]
	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0x1B784F4", Offset = "0x1B744F4", Length = "0xB0")]
	public static void EntryPoint(ref QueryPresenceCallbackInfoInternal data)
	{
	}
}
