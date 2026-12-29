using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000329")]
internal static class OnJoinGameAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000934")]
	private static OnJoinGameAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000325")]
	public static OnJoinGameAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x1B77C98", Offset = "0x1B73C98", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinGameAcceptedCallbackInternal))]
	[Token(Token = "0x6000EB5")]
	[Address(RVA = "0x1B77BE8", Offset = "0x1B73BE8", Length = "0xB0")]
	public static void EntryPoint(ref JoinGameAcceptedCallbackInfoInternal data)
	{
	}
}
