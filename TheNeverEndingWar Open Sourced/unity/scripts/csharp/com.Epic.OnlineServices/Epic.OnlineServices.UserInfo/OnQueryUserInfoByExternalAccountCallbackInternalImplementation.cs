using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000042")]
internal static class OnQueryUserInfoByExternalAccountCallbackInternalImplementation
{
	[Token(Token = "0x40001AB")]
	private static OnQueryUserInfoByExternalAccountCallbackInternal s_Delegate;

	[Token(Token = "0x1700002A")]
	public static OnQueryUserInfoByExternalAccountCallbackInternal Delegate
	{
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x1B48E1C", Offset = "0x1B44E1C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByExternalAccountCallbackInternal))]
	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x1B48D68", Offset = "0x1B44D68", Length = "0xB4")]
	public static void EntryPoint(ref QueryUserInfoByExternalAccountCallbackInfoInternal data)
	{
	}
}
