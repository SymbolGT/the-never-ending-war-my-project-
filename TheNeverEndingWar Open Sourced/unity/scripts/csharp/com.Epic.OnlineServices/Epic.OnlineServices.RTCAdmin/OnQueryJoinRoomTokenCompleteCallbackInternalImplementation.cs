using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B3")]
internal static class OnQueryJoinRoomTokenCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F8")]
	private static OnQueryJoinRoomTokenCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000298")]
	public static OnQueryJoinRoomTokenCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CD6")]
		[Address(RVA = "0x1B702A0", Offset = "0x1B6C2A0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryJoinRoomTokenCompleteCallbackInternal))]
	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0x1B701F0", Offset = "0x1B6C1F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data)
	{
	}
}
