using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F5")]
internal static class OnUpdateReceivingCallbackInternalImplementation
{
	[Token(Token = "0x400062E")]
	private static OnUpdateReceivingCallbackInternal s_Delegate;

	[Token(Token = "0x170001C8")]
	public static OnUpdateReceivingCallbackInternal Delegate
	{
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0x1B63B8C", Offset = "0x1B5FB8C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
	[Token(Token = "0x60009EF")]
	[Address(RVA = "0x1B63AD8", Offset = "0x1B5FAD8", Length = "0xB4")]
	public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data)
	{
	}
}
