using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000150")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000488")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700012C")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x1B58AF4", Offset = "0x1B54AF4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	[Token(Token = "0x6000790")]
	[Address(RVA = "0x1B58A48", Offset = "0x1B54A48", Length = "0xAC")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
	}
}
