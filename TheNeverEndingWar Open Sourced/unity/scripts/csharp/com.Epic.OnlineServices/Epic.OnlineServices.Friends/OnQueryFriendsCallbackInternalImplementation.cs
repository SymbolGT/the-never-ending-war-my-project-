using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200058B")]
internal static class OnQueryFriendsCallbackInternalImplementation
{
	[Token(Token = "0x4000F03")]
	private static OnQueryFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700057E")]
	public static OnQueryFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x600178E")]
		[Address(RVA = "0x1B9E050", Offset = "0x1B9A050", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFriendsCallbackInternal))]
	[Token(Token = "0x600178F")]
	[Address(RVA = "0x1B9FB0C", Offset = "0x1B9BB0C", Length = "0xB4")]
	public static void EntryPoint(ref QueryFriendsCallbackInfoInternal data)
	{
	}
}
