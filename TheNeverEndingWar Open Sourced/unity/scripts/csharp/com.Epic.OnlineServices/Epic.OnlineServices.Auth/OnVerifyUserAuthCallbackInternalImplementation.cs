using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007FB")]
internal static class OnVerifyUserAuthCallbackInternalImplementation
{
	[Token(Token = "0x4001617")]
	private static OnVerifyUserAuthCallbackInternal s_Delegate;

	[Token(Token = "0x1700082D")]
	public static OnVerifyUserAuthCallbackInternal Delegate
	{
		[Token(Token = "0x6002124")]
		[Address(RVA = "0x1BC7754", Offset = "0x1BC3754", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnVerifyUserAuthCallbackInternal))]
	[Token(Token = "0x6002125")]
	[Address(RVA = "0x1BC76A8", Offset = "0x1BC36A8", Length = "0xAC")]
	public static void EntryPoint(ref VerifyUserAuthCallbackInfoInternal data)
	{
	}
}
