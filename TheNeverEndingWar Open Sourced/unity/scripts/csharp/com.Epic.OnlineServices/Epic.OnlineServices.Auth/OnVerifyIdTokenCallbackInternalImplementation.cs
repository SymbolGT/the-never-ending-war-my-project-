using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F8")]
internal static class OnVerifyIdTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001616")]
	private static OnVerifyIdTokenCallbackInternal s_Delegate;

	[Token(Token = "0x1700082C")]
	public static OnVerifyIdTokenCallbackInternal Delegate
	{
		[Token(Token = "0x600211A")]
		[Address(RVA = "0x1BC72D4", Offset = "0x1BC32D4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
	[Token(Token = "0x600211B")]
	[Address(RVA = "0x1BC721C", Offset = "0x1BC321C", Length = "0xB8")]
	public static void EntryPoint(ref VerifyIdTokenCallbackInfoInternal data)
	{
	}
}
