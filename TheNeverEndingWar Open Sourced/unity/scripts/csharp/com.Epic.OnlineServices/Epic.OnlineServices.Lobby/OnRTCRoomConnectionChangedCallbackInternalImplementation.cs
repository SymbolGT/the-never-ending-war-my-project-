using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004BC")]
internal static class OnRTCRoomConnectionChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000D26")]
	private static OnRTCRoomConnectionChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170004B0")]
	public static OnRTCRoomConnectionChangedCallbackInternal Delegate
	{
		[Token(Token = "0x600149C")]
		[Address(RVA = "0x1B890A4", Offset = "0x1B850A4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRTCRoomConnectionChangedCallbackInternal))]
	[Token(Token = "0x600149D")]
	[Address(RVA = "0x1B937FC", Offset = "0x1B8F7FC", Length = "0xB0")]
	public static void EntryPoint(ref RTCRoomConnectionChangedCallbackInfoInternal data)
	{
	}
}
