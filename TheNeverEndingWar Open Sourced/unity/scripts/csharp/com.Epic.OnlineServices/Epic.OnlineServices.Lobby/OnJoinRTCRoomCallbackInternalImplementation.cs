using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000495")]
internal static class OnJoinRTCRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000D19")]
	private static OnJoinRTCRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170004A3")]
	public static OnJoinRTCRoomCallbackInternal Delegate
	{
		[Token(Token = "0x600141A")]
		[Address(RVA = "0x1B8A79C", Offset = "0x1B8679C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinRTCRoomCallbackInternal))]
	[Token(Token = "0x600141B")]
	[Address(RVA = "0x1B90650", Offset = "0x1B8C650", Length = "0xB4")]
	public static void EntryPoint(ref JoinRTCRoomCallbackInfoInternal data)
	{
	}
}
