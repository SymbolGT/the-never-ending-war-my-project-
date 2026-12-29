using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002DE")]
internal static class OnDisconnectedCallbackInternalImplementation
{
	[Token(Token = "0x4000886")]
	private static OnDisconnectedCallbackInternal s_Delegate;

	[Token(Token = "0x170002DA")]
	public static OnDisconnectedCallbackInternal Delegate
	{
		[Token(Token = "0x6000D98")]
		[Address(RVA = "0x1B72B4C", Offset = "0x1B6EB4C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDisconnectedCallbackInternal))]
	[Token(Token = "0x6000D99")]
	[Address(RVA = "0x1B72A9C", Offset = "0x1B6EA9C", Length = "0xB0")]
	public static void EntryPoint(ref DisconnectedCallbackInfoInternal data)
	{
	}
}
