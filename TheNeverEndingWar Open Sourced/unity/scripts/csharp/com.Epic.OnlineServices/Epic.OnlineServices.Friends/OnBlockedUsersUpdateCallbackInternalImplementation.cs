using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000581")]
internal static class OnBlockedUsersUpdateCallbackInternalImplementation
{
	[Token(Token = "0x4000EEF")]
	private static OnBlockedUsersUpdateCallbackInternal s_Delegate;

	[Token(Token = "0x17000571")]
	public static OnBlockedUsersUpdateCallbackInternal Delegate
	{
		[Token(Token = "0x6001760")]
		[Address(RVA = "0x1B9D574", Offset = "0x1B99574", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnBlockedUsersUpdateCallbackInternal))]
	[Token(Token = "0x6001761")]
	[Address(RVA = "0x1B9F0A8", Offset = "0x1B9B0A8", Length = "0xB0")]
	public static void EntryPoint(ref OnBlockedUsersUpdateInfoInternal data)
	{
	}
}
