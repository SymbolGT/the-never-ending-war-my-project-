using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B9")]
internal static class OnQueryInvitesCallbackInternalImplementation
{
	[Token(Token = "0x4000D25")]
	private static OnQueryInvitesCallbackInternal s_Delegate;

	[Token(Token = "0x170004AF")]
	public static OnQueryInvitesCallbackInternal Delegate
	{
		[Token(Token = "0x6001492")]
		[Address(RVA = "0x1B8B51C", Offset = "0x1B8751C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
	[Token(Token = "0x6001493")]
	[Address(RVA = "0x1B93428", Offset = "0x1B8F428", Length = "0xB4")]
	public static void EntryPoint(ref QueryInvitesCallbackInfoInternal data)
	{
	}
}
