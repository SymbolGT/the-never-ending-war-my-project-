using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000591")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000F05")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x17000580")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60017A2")]
		[Address(RVA = "0x1B9E6C0", Offset = "0x1B9A6C0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	[Token(Token = "0x60017A3")]
	[Address(RVA = "0x1BA02B0", Offset = "0x1B9C2B0", Length = "0xB0")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
	}
}
