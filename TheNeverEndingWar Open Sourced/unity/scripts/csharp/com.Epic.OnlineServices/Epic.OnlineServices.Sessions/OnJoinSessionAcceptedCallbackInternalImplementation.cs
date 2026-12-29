using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013E")]
internal static class OnJoinSessionAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000482")]
	private static OnJoinSessionAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000126")]
	public static OnJoinSessionAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6000753")]
		[Address(RVA = "0x1B56FE0", Offset = "0x1B52FE0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionAcceptedCallbackInternal))]
	[Token(Token = "0x6000754")]
	[Address(RVA = "0x1B56F2C", Offset = "0x1B52F2C", Length = "0xB4")]
	public static void EntryPoint(ref JoinSessionAcceptedCallbackInfoInternal data)
	{
	}
}
