using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002ED")]
internal static class OnRoomStatisticsUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x400088B")]
	private static OnRoomStatisticsUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x170002DF")]
	public static OnRoomStatisticsUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x6000DCA")]
		[Address(RVA = "0x1B741E8", Offset = "0x1B701E8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRoomStatisticsUpdatedCallbackInternal))]
	[Token(Token = "0x6000DCB")]
	[Address(RVA = "0x1B74138", Offset = "0x1B70138", Length = "0xB0")]
	public static void EntryPoint(ref RoomStatisticsUpdatedInfoInternal data)
	{
	}
}
