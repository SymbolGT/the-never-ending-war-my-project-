using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015C")]
internal static class OnSessionInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x400048C")]
	private static OnSessionInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000130")]
	public static OnSessionInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x1B59D08", Offset = "0x1B55D08", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteRejectedCallbackInternal))]
	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x1B59C58", Offset = "0x1B55C58", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteRejectedCallbackInfoInternal data)
	{
	}
}
