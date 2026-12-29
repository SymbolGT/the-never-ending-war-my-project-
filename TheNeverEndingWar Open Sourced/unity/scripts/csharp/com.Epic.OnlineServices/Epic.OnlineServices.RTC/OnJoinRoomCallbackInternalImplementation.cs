using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E1")]
internal static class OnJoinRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000887")]
	private static OnJoinRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170002DB")]
	public static OnJoinRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0x1B72FD0", Offset = "0x1B6EFD0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinRoomCallbackInternal))]
	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0x1B72F20", Offset = "0x1B6EF20", Length = "0xB0")]
	public static void EntryPoint(ref JoinRoomCallbackInfoInternal data)
	{
	}
}
