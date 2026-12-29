using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200026A")]
internal static class OnUpdateReceivingCallbackInternalImplementation
{
	[Token(Token = "0x400070C")]
	private static OnUpdateReceivingCallbackInternal s_Delegate;

	[Token(Token = "0x1700023C")]
	public static OnUpdateReceivingCallbackInternal Delegate
	{
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x1B6A868", Offset = "0x1B66868", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
	[Token(Token = "0x6000B9C")]
	[Address(RVA = "0x1B6A7B4", Offset = "0x1B667B4", Length = "0xB4")]
	public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data)
	{
	}
}
