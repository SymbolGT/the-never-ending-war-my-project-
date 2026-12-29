using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000240")]
internal static class OnAudioInputStateCallbackInternalImplementation
{
	[Token(Token = "0x40006E2")]
	private static OnAudioInputStateCallbackInternal s_Delegate;

	[Token(Token = "0x1700021C")]
	public static OnAudioInputStateCallbackInternal Delegate
	{
		[Token(Token = "0x6000AFF")]
		[Address(RVA = "0x1B674F0", Offset = "0x1B634F0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioInputStateCallbackInternal))]
	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x1B67440", Offset = "0x1B63440", Length = "0xB0")]
	public static void EntryPoint(ref AudioInputStateCallbackInfoInternal data)
	{
	}
}
