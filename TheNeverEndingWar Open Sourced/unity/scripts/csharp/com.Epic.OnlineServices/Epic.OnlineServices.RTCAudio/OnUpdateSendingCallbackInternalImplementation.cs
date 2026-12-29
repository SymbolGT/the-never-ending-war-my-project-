using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000270")]
internal static class OnUpdateSendingCallbackInternalImplementation
{
	[Token(Token = "0x400070E")]
	private static OnUpdateSendingCallbackInternal s_Delegate;

	[Token(Token = "0x1700023E")]
	public static OnUpdateSendingCallbackInternal Delegate
	{
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0x1B6B170", Offset = "0x1B67170", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	[Token(Token = "0x6000BB0")]
	[Address(RVA = "0x1B6B0C0", Offset = "0x1B670C0", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data)
	{
	}
}
