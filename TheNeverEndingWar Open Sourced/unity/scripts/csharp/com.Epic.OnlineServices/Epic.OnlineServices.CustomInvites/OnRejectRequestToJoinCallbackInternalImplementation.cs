using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200064D")]
internal static class OnRejectRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x400113A")]
	private static OnRejectRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000662")]
	public static OnRejectRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001A96")]
		[Address(RVA = "0x1BAA504", Offset = "0x1BA6504", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001A97")]
	[Address(RVA = "0x1BAC670", Offset = "0x1BA8670", Length = "0xB0")]
	public static void EntryPoint(ref RejectRequestToJoinCallbackInfoInternal data)
	{
	}
}
