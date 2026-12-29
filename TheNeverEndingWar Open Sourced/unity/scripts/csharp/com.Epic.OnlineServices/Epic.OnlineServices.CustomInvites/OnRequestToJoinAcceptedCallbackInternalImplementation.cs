using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000650")]
internal static class OnRequestToJoinAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x400113B")]
	private static OnRequestToJoinAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000663")]
	public static OnRequestToJoinAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AA0")]
		[Address(RVA = "0x1BA9770", Offset = "0x1BA5770", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinAcceptedCallbackInternal))]
	[Token(Token = "0x6001AA1")]
	[Address(RVA = "0x1BACA40", Offset = "0x1BA8A40", Length = "0xB4")]
	public static void EntryPoint(ref OnRequestToJoinAcceptedCallbackInfoInternal data)
	{
	}
}
