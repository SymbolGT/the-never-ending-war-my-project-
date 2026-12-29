using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D9")]
internal static class OnVerifyIdTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001243")]
	private static OnVerifyIdTokenCallbackInternal s_Delegate;

	[Token(Token = "0x170006E3")]
	public static OnVerifyIdTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001CA2")]
		[Address(RVA = "0x1BB60C0", Offset = "0x1BB20C0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
	[Token(Token = "0x6001CA3")]
	[Address(RVA = "0x1BB6008", Offset = "0x1BB2008", Length = "0xB8")]
	public static void EntryPoint(ref VerifyIdTokenCallbackInfoInternal data)
	{
	}
}
