using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000246")]
internal static class OnParticipantUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x40006E4")]
	private static OnParticipantUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x1700021E")]
	public static OnParticipantUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x6000B13")]
		[Address(RVA = "0x1B67DF8", Offset = "0x1B63DF8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
	[Token(Token = "0x6000B14")]
	[Address(RVA = "0x1B67D48", Offset = "0x1B63D48", Length = "0xB0")]
	public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data)
	{
	}
}
