using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E7")]
internal static class OnParticipantStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000889")]
	private static OnParticipantStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170002DD")]
	public static OnParticipantStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x1B738DC", Offset = "0x1B6F8DC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantStatusChangedCallbackInternal))]
	[Token(Token = "0x6000DB7")]
	[Address(RVA = "0x1B73828", Offset = "0x1B6F828", Length = "0xB4")]
	public static void EntryPoint(ref ParticipantStatusChangedCallbackInfoInternal data)
	{
	}
}
