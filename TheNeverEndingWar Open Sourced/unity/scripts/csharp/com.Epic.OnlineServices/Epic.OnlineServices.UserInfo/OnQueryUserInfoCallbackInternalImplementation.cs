using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000045")]
internal static class OnQueryUserInfoCallbackInternalImplementation
{
	[Token(Token = "0x40001AC")]
	private static OnQueryUserInfoCallbackInternal s_Delegate;

	[Token(Token = "0x1700002B")]
	public static OnQueryUserInfoCallbackInternal Delegate
	{
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x1B492A0", Offset = "0x1B452A0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoCallbackInternal))]
	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x1B491F0", Offset = "0x1B451F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryUserInfoCallbackInfoInternal data)
	{
	}
}
