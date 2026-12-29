using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200023A")]
internal static class OnAudioBeforeSendCallbackInternalImplementation
{
	[Token(Token = "0x40006E0")]
	private static OnAudioBeforeSendCallbackInternal s_Delegate;

	[Token(Token = "0x1700021A")]
	public static OnAudioBeforeSendCallbackInternal Delegate
	{
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0x1B66BF0", Offset = "0x1B62BF0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeSendCallbackInternal))]
	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x1B66B3C", Offset = "0x1B62B3C", Length = "0xB4")]
	public static void EntryPoint(ref AudioBeforeSendCallbackInfoInternal data)
	{
	}
}
