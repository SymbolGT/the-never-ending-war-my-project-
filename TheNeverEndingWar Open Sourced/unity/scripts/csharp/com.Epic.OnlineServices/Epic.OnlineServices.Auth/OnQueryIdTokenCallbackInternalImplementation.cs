using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F5")]
internal static class OnQueryIdTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001615")]
	private static OnQueryIdTokenCallbackInternal s_Delegate;

	[Token(Token = "0x1700082B")]
	public static OnQueryIdTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6002110")]
		[Address(RVA = "0x1BC6E48", Offset = "0x1BC2E48", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryIdTokenCallbackInternal))]
	[Token(Token = "0x6002111")]
	[Address(RVA = "0x1BC6D98", Offset = "0x1BC2D98", Length = "0xB0")]
	public static void EntryPoint(ref QueryIdTokenCallbackInfoInternal data)
	{
	}
}
