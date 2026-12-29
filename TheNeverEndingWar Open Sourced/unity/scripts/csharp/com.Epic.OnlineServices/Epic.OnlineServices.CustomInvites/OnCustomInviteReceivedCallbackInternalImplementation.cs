using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000645")]
internal static class OnCustomInviteReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400112E")]
	private static OnCustomInviteReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700065A")]
	public static OnCustomInviteReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001A74")]
		[Address(RVA = "0x1BA92F8", Offset = "0x1BA52F8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteReceivedCallbackInternal))]
	[Token(Token = "0x6001A75")]
	[Address(RVA = "0x1BABD34", Offset = "0x1BA7D34", Length = "0xB0")]
	public static void EntryPoint(ref OnCustomInviteReceivedCallbackInfoInternal data)
	{
	}
}
