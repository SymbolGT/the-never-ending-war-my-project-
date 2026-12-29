using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000156")]
internal static class OnSessionInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x400048A")]
	private static OnSessionInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012E")]
	public static OnSessionInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x1B59400", Offset = "0x1B55400", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteAcceptedCallbackInternal))]
	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x1B59350", Offset = "0x1B55350", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteAcceptedCallbackInfoInternal data)
	{
	}
}
