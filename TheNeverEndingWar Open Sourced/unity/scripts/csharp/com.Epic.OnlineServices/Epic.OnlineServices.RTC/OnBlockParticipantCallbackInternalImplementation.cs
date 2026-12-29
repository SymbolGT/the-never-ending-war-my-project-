using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002DB")]
internal static class OnBlockParticipantCallbackInternalImplementation
{
	[Token(Token = "0x4000885")]
	private static OnBlockParticipantCallbackInternal s_Delegate;

	[Token(Token = "0x170002D9")]
	public static OnBlockParticipantCallbackInternal Delegate
	{
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0x1B726C8", Offset = "0x1B6E6C8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnBlockParticipantCallbackInternal))]
	[Token(Token = "0x6000D8F")]
	[Address(RVA = "0x1B72614", Offset = "0x1B6E614", Length = "0xB4")]
	public static void EntryPoint(ref BlockParticipantCallbackInfoInternal data)
	{
	}
}
