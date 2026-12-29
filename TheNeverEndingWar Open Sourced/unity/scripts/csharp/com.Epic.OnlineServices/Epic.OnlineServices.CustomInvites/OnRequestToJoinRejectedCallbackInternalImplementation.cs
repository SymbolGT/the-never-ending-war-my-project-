using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000658")]
internal static class OnRequestToJoinRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4001143")]
	private static OnRequestToJoinRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000669")]
	public static OnRequestToJoinRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001ABE")]
		[Address(RVA = "0x1BA9BE8", Offset = "0x1BA5BE8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinRejectedCallbackInternal))]
	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0x1BAD31C", Offset = "0x1BA931C", Length = "0xB4")]
	public static void EntryPoint(ref OnRequestToJoinRejectedCallbackInfoInternal data)
	{
	}
}
