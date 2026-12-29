using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F2")]
internal static class OnParticipantUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x400062D")]
	private static OnParticipantUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x170001C7")]
	public static OnParticipantUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x1B63704", Offset = "0x1B5F704", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
	[Token(Token = "0x60009E5")]
	[Address(RVA = "0x1B63654", Offset = "0x1B5F654", Length = "0xB0")]
	public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data)
	{
	}
}
