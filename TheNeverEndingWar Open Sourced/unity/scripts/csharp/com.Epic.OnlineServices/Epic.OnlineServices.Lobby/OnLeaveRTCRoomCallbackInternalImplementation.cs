using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A1")]
internal static class OnLeaveRTCRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000D1D")]
	private static OnLeaveRTCRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170004A7")]
	public static OnLeaveRTCRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6001442")]
		[Address(RVA = "0x1B8AE40", Offset = "0x1B86E40", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveRTCRoomCallbackInternal))]
	[Token(Token = "0x6001443")]
	[Address(RVA = "0x1B915A0", Offset = "0x1B8D5A0", Length = "0xB4")]
	public static void EntryPoint(ref LeaveRTCRoomCallbackInfoInternal data)
	{
	}
}
