using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200065D")]
internal static class OnRequestToJoinResponseReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400114A")]
	private static OnRequestToJoinResponseReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700066E")]
	public static OnRequestToJoinResponseReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AD2")]
		[Address(RVA = "0x1BA9E24", Offset = "0x1BA5E24", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinResponseReceivedCallbackInternal))]
	[Token(Token = "0x6001AD3")]
	[Address(RVA = "0x1BAD824", Offset = "0x1BA9824", Length = "0xB0")]
	public static void EntryPoint(ref RequestToJoinResponseReceivedCallbackInfoInternal data)
	{
	}
}
