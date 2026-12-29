using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200023D")]
internal static class OnAudioDevicesChangedCallbackInternalImplementation
{
	[Token(Token = "0x40006E1")]
	private static OnAudioDevicesChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700021B")]
	public static OnAudioDevicesChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x1B6706C", Offset = "0x1B6306C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioDevicesChangedCallbackInternal))]
	[Token(Token = "0x6000AF6")]
	[Address(RVA = "0x1B66FC4", Offset = "0x1B62FC4", Length = "0xA8")]
	public static void EntryPoint(ref AudioDevicesChangedCallbackInfoInternal data)
	{
	}
}
