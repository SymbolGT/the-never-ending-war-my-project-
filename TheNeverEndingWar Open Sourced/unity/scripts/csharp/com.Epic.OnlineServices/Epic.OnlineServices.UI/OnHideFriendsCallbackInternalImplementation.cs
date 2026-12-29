using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000079")]
internal static class OnHideFriendsCallbackInternalImplementation
{
	[Token(Token = "0x40002AA")]
	private static OnHideFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700005E")]
	public static OnHideFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x1B4B6D4", Offset = "0x1B476D4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnHideFriendsCallbackInternal))]
	[Token(Token = "0x6000476")]
	[Address(RVA = "0x1B4B620", Offset = "0x1B47620", Length = "0xB4")]
	public static void EntryPoint(ref HideFriendsCallbackInfoInternal data)
	{
	}
}
