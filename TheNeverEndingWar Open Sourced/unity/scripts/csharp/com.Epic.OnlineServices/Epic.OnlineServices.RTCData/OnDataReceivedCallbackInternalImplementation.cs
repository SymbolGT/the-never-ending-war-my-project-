using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EF")]
internal static class OnDataReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400062C")]
	private static OnDataReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170001C6")]
	public static OnDataReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x1B63280", Offset = "0x1B5F280", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x1B631CC", Offset = "0x1B5F1CC", Length = "0xB4")]
	public static void EntryPoint(ref DataReceivedCallbackInfoInternal data)
	{
	}
}
