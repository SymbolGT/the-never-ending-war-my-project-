using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200003F")]
internal static class OnQueryUserInfoByDisplayNameCallbackInternalImplementation
{
	[Token(Token = "0x40001AA")]
	private static OnQueryUserInfoByDisplayNameCallbackInternal s_Delegate;

	[Token(Token = "0x17000029")]
	public static OnQueryUserInfoByDisplayNameCallbackInternal Delegate
	{
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x1B48994", Offset = "0x1B44994", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByDisplayNameCallbackInternal))]
	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x1B488E4", Offset = "0x1B448E4", Length = "0xB0")]
	public static void EntryPoint(ref QueryUserInfoByDisplayNameCallbackInfoInternal data)
	{
	}
}
