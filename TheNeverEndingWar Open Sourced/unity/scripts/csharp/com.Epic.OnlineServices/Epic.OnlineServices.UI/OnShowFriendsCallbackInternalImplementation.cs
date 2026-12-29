using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200008B")]
internal static class OnShowFriendsCallbackInternalImplementation
{
	[Token(Token = "0x40002C8")]
	private static OnShowFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700006A")]
	public static OnShowFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0x1B4CB04", Offset = "0x1B48B04", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowFriendsCallbackInternal))]
	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1B4CA50", Offset = "0x1B48A50", Length = "0xB4")]
	public static void EntryPoint(ref ShowFriendsCallbackInfoInternal data)
	{
	}
}
