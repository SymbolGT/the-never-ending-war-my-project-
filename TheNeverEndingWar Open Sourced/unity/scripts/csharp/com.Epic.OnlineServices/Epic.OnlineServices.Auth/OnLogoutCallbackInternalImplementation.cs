using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F2")]
internal static class OnLogoutCallbackInternalImplementation
{
	[Token(Token = "0x4001614")]
	private static OnLogoutCallbackInternal s_Delegate;

	[Token(Token = "0x1700082A")]
	public static OnLogoutCallbackInternal Delegate
	{
		[Token(Token = "0x6002106")]
		[Address(RVA = "0x1BC69C4", Offset = "0x1BC29C4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
	[Token(Token = "0x6002107")]
	[Address(RVA = "0x1BC6910", Offset = "0x1BC2910", Length = "0xB4")]
	public static void EntryPoint(ref LogoutCallbackInfoInternal data)
	{
	}
}
