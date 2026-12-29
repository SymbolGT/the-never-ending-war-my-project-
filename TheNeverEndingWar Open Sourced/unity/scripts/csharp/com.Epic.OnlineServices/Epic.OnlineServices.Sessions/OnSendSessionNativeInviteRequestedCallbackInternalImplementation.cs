using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000153")]
internal static class OnSendSessionNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000489")]
	private static OnSendSessionNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012D")]
	public static OnSendSessionNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000799")]
		[Address(RVA = "0x1B58F7C", Offset = "0x1B54F7C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendSessionNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x600079A")]
	[Address(RVA = "0x1B58EC8", Offset = "0x1B54EC8", Length = "0xB4")]
	public static void EntryPoint(ref SendSessionNativeInviteRequestedCallbackInfoInternal data)
	{
	}
}
