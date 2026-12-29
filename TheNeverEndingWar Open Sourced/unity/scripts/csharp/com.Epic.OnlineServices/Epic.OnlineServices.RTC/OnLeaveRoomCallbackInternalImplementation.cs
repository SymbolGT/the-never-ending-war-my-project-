using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E4")]
internal static class OnLeaveRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000888")]
	private static OnLeaveRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170002DC")]
	public static OnLeaveRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6000DAC")]
		[Address(RVA = "0x1B73454", Offset = "0x1B6F454", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveRoomCallbackInternal))]
	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0x1B733A4", Offset = "0x1B6F3A4", Length = "0xB0")]
	public static void EntryPoint(ref LeaveRoomCallbackInfoInternal data)
	{
	}
}
