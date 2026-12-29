using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002EA")]
internal static class OnRoomBeforeJoinCallbackInternalImplementation
{
	[Token(Token = "0x400088A")]
	private static OnRoomBeforeJoinCallbackInternal s_Delegate;

	[Token(Token = "0x170002DE")]
	public static OnRoomBeforeJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0x1B73D64", Offset = "0x1B6FD64", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRoomBeforeJoinCallbackInternal))]
	[Token(Token = "0x6000DC1")]
	[Address(RVA = "0x1B73CB0", Offset = "0x1B6FCB0", Length = "0xB4")]
	public static void EntryPoint(ref RoomBeforeJoinCallbackInfoInternal data)
	{
	}
}
