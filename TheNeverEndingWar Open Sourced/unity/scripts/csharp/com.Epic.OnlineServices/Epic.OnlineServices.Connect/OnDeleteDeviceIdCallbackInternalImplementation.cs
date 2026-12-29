using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006BE")]
internal static class OnDeleteDeviceIdCallbackInternalImplementation
{
	[Token(Token = "0x400123A")]
	private static OnDeleteDeviceIdCallbackInternal s_Delegate;

	[Token(Token = "0x170006DA")]
	public static OnDeleteDeviceIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001C48")]
		[Address(RVA = "0x1BB37F8", Offset = "0x1BAF7F8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteDeviceIdCallbackInternal))]
	[Token(Token = "0x6001C49")]
	[Address(RVA = "0x1BB374C", Offset = "0x1BAF74C", Length = "0xAC")]
	public static void EntryPoint(ref DeleteDeviceIdCallbackInfoInternal data)
	{
	}
}
