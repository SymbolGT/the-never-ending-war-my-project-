using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000273")]
internal static class OnUpdateSendingVolumeCallbackInternalImplementation
{
	[Token(Token = "0x400070F")]
	private static OnUpdateSendingVolumeCallbackInternal s_Delegate;

	[Token(Token = "0x1700023F")]
	public static OnUpdateSendingVolumeCallbackInternal Delegate
	{
		[Token(Token = "0x6000BB9")]
		[Address(RVA = "0x1B6B5F4", Offset = "0x1B675F4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingVolumeCallbackInternal))]
	[Token(Token = "0x6000BBA")]
	[Address(RVA = "0x1B6B544", Offset = "0x1B67544", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingVolumeCallbackInfoInternal data)
	{
	}
}
