using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087E")]
internal static class OnIncomingPacketQueueFullCallbackInternalImplementation
{
	[Token(Token = "0x40017C7")]
	private static OnIncomingPacketQueueFullCallbackInternal s_Delegate;

	[Token(Token = "0x170008D2")]
	public static OnIncomingPacketQueueFullCallbackInternal Delegate
	{
		[Token(Token = "0x6002337")]
		[Address(RVA = "0x1BCD3F0", Offset = "0x1BC93F0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnIncomingPacketQueueFullCallbackInternal))]
	[Token(Token = "0x6002338")]
	[Address(RVA = "0x1BD08B0", Offset = "0x1BCC8B0", Length = "0xB0")]
	public static void EntryPoint(ref OnIncomingPacketQueueFullInfoInternal data)
	{
	}
}
