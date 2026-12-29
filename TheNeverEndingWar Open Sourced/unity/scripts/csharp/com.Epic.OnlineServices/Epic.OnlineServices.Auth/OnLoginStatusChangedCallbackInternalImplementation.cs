using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007EF")]
internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4001613")]
	private static OnLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000829")]
	public static OnLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x60020FC")]
		[Address(RVA = "0x1BC653C", Offset = "0x1BC253C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
	[Token(Token = "0x60020FD")]
	[Address(RVA = "0x1BC6488", Offset = "0x1BC2488", Length = "0xB4")]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
	{
	}
}
