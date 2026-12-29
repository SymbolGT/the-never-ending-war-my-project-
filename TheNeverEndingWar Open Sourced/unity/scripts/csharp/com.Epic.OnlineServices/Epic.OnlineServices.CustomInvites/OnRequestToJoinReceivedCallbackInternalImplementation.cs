using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000655")]
internal static class OnRequestToJoinReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4001142")]
	private static OnRequestToJoinReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x17000668")]
	public static OnRequestToJoinReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0x1BA99AC", Offset = "0x1BA59AC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinReceivedCallbackInternal))]
	[Token(Token = "0x6001AB5")]
	[Address(RVA = "0x1BACF48", Offset = "0x1BA8F48", Length = "0xB4")]
	public static void EntryPoint(ref RequestToJoinReceivedCallbackInfoInternal data)
	{
	}
}
