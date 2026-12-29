using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200063D")]
internal static class OnAcceptRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x4001122")]
	private static OnAcceptRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000652")]
	public static OnAcceptRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001A52")]
		[Address(RVA = "0x1BA8E80", Offset = "0x1BA4E80", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAcceptRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001A53")]
	[Address(RVA = "0x1BAB3F8", Offset = "0x1BA73F8", Length = "0xB0")]
	public static void EntryPoint(ref AcceptRequestToJoinCallbackInfoInternal data)
	{
	}
}
