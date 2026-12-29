using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000243")]
internal static class OnAudioOutputStateCallbackInternalImplementation
{
	[Token(Token = "0x40006E3")]
	private static OnAudioOutputStateCallbackInternal s_Delegate;

	[Token(Token = "0x1700021D")]
	public static OnAudioOutputStateCallbackInternal Delegate
	{
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x1B67974", Offset = "0x1B63974", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioOutputStateCallbackInternal))]
	[Token(Token = "0x6000B0A")]
	[Address(RVA = "0x1B678C4", Offset = "0x1B638C4", Length = "0xB0")]
	public static void EntryPoint(ref AudioOutputStateCallbackInfoInternal data)
	{
	}
}
