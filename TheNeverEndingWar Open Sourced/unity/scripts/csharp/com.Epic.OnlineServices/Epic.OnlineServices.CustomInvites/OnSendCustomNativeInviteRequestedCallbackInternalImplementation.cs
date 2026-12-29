using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000663")]
internal static class OnSendCustomNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x400114C")]
	private static OnSendCustomNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000670")]
	public static OnSendCustomNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AE6")]
		[Address(RVA = "0x1BAA060", Offset = "0x1BA6060", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendCustomNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x6001AE7")]
	[Address(RVA = "0x1BADFC4", Offset = "0x1BA9FC4", Length = "0xB4")]
	public static void EntryPoint(ref SendCustomNativeInviteRequestedCallbackInfoInternal data)
	{
	}
}
