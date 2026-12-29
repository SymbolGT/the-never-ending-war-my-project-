using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000237")]
internal static class OnAudioBeforeRenderCallbackInternalImplementation
{
	[Token(Token = "0x40006DF")]
	private static OnAudioBeforeRenderCallbackInternal s_Delegate;

	[Token(Token = "0x17000219")]
	public static OnAudioBeforeRenderCallbackInternal Delegate
	{
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x1B66768", Offset = "0x1B62768", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeRenderCallbackInternal))]
	[Token(Token = "0x6000AE2")]
	[Address(RVA = "0x1B666B4", Offset = "0x1B626B4", Length = "0xB4")]
	public static void EntryPoint(ref AudioBeforeRenderCallbackInfoInternal data)
	{
	}
}
