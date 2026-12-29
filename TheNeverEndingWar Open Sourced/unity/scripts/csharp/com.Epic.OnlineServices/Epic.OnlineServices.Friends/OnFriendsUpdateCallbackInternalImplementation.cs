using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000586")]
internal static class OnFriendsUpdateCallbackInternalImplementation
{
	[Token(Token = "0x4000EF8")]
	private static OnFriendsUpdateCallbackInternal s_Delegate;

	[Token(Token = "0x17000577")]
	public static OnFriendsUpdateCallbackInternal Delegate
	{
		[Token(Token = "0x6001776")]
		[Address(RVA = "0x1B9D7B0", Offset = "0x1B997B0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnFriendsUpdateCallbackInternal))]
	[Token(Token = "0x6001777")]
	[Address(RVA = "0x1B9F5D8", Offset = "0x1B9B5D8", Length = "0xB0")]
	public static void EntryPoint(ref OnFriendsUpdateInfoInternal data)
	{
	}
}
