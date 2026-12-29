using Cpp2ILInjected;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E0")]
internal static class OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40005FB")]
	private static OnSendPlayerBehaviorReportCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170001B3")]
	public static OnSendPlayerBehaviorReportCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x1B62634", Offset = "0x1B5E634", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendPlayerBehaviorReportCompleteCallbackInternal))]
	[Token(Token = "0x60009A0")]
	[Address(RVA = "0x1B62588", Offset = "0x1B5E588", Length = "0xAC")]
	public static void EntryPoint(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data)
	{
	}
}
