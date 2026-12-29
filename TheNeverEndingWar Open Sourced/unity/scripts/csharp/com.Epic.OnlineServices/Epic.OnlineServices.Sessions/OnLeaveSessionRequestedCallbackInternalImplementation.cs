using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000144")]
internal static class OnLeaveSessionRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000484")]
	private static OnLeaveSessionRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000128")]
	public static OnLeaveSessionRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000767")]
		[Address(RVA = "0x1B578E8", Offset = "0x1B538E8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveSessionRequestedCallbackInternal))]
	[Token(Token = "0x6000768")]
	[Address(RVA = "0x1B57834", Offset = "0x1B53834", Length = "0xB4")]
	public static void EntryPoint(ref LeaveSessionRequestedCallbackInfoInternal data)
	{
	}
}
