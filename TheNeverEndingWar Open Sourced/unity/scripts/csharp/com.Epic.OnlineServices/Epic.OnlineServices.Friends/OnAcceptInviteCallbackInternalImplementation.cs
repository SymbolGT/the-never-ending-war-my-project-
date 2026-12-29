using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200057E")]
internal static class OnAcceptInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000EEE")]
	private static OnAcceptInviteCallbackInternal s_Delegate;

	[Token(Token = "0x17000570")]
	public static OnAcceptInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001756")]
		[Address(RVA = "0x1B9D338", Offset = "0x1B99338", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAcceptInviteCallbackInternal))]
	[Token(Token = "0x6001757")]
	[Address(RVA = "0x1B9ECD8", Offset = "0x1B9ACD8", Length = "0xB0")]
	public static void EntryPoint(ref AcceptInviteCallbackInfoInternal data)
	{
	}
}
