using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F8")]
internal static class OnUpdateSendingCallbackInternalImplementation
{
	[Token(Token = "0x400062F")]
	private static OnUpdateSendingCallbackInternal s_Delegate;

	[Token(Token = "0x170001C9")]
	public static OnUpdateSendingCallbackInternal Delegate
	{
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x1B64010", Offset = "0x1B60010", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	[Token(Token = "0x60009F9")]
	[Address(RVA = "0x1B63F60", Offset = "0x1B5FF60", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data)
	{
	}
}
