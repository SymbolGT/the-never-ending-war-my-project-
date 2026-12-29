using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B5")]
internal static class OnAuthExpirationCallbackInternalImplementation
{
	[Token(Token = "0x4001237")]
	private static OnAuthExpirationCallbackInternal s_Delegate;

	[Token(Token = "0x170006D7")]
	public static OnAuthExpirationCallbackInternal Delegate
	{
		[Token(Token = "0x6001C2A")]
		[Address(RVA = "0x1BB2A70", Offset = "0x1BAEA70", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnAuthExpirationCallbackInternal))]
	[Token(Token = "0x6001C2B")]
	[Address(RVA = "0x1BB29C4", Offset = "0x1BAE9C4", Length = "0xAC")]
	public static void EntryPoint(ref AuthExpirationCallbackInfoInternal data)
	{
	}
}
