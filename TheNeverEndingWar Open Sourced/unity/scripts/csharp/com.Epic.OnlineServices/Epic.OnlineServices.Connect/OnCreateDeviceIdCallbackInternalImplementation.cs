using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B8")]
internal static class OnCreateDeviceIdCallbackInternalImplementation
{
	[Token(Token = "0x4001238")]
	private static OnCreateDeviceIdCallbackInternal s_Delegate;

	[Token(Token = "0x170006D8")]
	public static OnCreateDeviceIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001C34")]
		[Address(RVA = "0x1BB2EF0", Offset = "0x1BAEEF0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateDeviceIdCallbackInternal))]
	[Token(Token = "0x6001C35")]
	[Address(RVA = "0x1BB2E44", Offset = "0x1BAEE44", Length = "0xAC")]
	public static void EntryPoint(ref CreateDeviceIdCallbackInfoInternal data)
	{
	}
}
