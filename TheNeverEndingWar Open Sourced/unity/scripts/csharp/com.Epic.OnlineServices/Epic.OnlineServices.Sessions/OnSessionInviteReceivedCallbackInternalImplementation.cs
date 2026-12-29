using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000159")]
internal static class OnSessionInviteReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400048B")]
	private static OnSessionInviteReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012F")]
	public static OnSessionInviteReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0x1B59884", Offset = "0x1B55884", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteReceivedCallbackInternal))]
	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x1B597D4", Offset = "0x1B557D4", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteReceivedCallbackInfoInternal data)
	{
	}
}
