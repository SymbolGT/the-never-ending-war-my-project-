using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D3")]
internal static class OnTransferDeviceIdAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001241")]
	private static OnTransferDeviceIdAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006E1")]
	public static OnTransferDeviceIdAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C8E")]
		[Address(RVA = "0x1BB57AC", Offset = "0x1BB17AC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnTransferDeviceIdAccountCallbackInternal))]
	[Token(Token = "0x6001C8F")]
	[Address(RVA = "0x1BB56F8", Offset = "0x1BB16F8", Length = "0xB4")]
	public static void EntryPoint(ref TransferDeviceIdAccountCallbackInfoInternal data)
	{
	}
}
