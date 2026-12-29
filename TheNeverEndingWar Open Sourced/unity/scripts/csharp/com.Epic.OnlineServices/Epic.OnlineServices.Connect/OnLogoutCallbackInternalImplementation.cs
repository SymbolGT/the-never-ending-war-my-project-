using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006CA")]
internal static class OnLogoutCallbackInternalImplementation
{
	[Token(Token = "0x400123E")]
	private static OnLogoutCallbackInternal s_Delegate;

	[Token(Token = "0x170006DE")]
	public static OnLogoutCallbackInternal Delegate
	{
		[Token(Token = "0x6001C70")]
		[Address(RVA = "0x1BB4A14", Offset = "0x1BB0A14", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
	[Token(Token = "0x6001C71")]
	[Address(RVA = "0x1BB4960", Offset = "0x1BB0960", Length = "0xB4")]
	public static void EntryPoint(ref LogoutCallbackInfoInternal data)
	{
	}
}
