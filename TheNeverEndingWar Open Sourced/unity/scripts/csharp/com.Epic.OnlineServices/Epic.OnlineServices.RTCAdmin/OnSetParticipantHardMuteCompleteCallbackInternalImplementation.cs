using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B6")]
internal static class OnSetParticipantHardMuteCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F9")]
	private static OnSetParticipantHardMuteCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000299")]
	public static OnSetParticipantHardMuteCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0x1B70720", Offset = "0x1B6C720", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetParticipantHardMuteCompleteCallbackInternal))]
	[Token(Token = "0x6000CE1")]
	[Address(RVA = "0x1B70674", Offset = "0x1B6C674", Length = "0xAC")]
	public static void EntryPoint(ref SetParticipantHardMuteCompleteCallbackInfoInternal data)
	{
	}
}
