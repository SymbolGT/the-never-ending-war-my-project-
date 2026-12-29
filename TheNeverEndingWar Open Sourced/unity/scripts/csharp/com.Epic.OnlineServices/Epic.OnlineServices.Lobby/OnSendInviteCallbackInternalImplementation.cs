using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C2")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000D28")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x170004B2")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60014B0")]
		[Address(RVA = "0x1B8BF38", Offset = "0x1B87F38", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	[Token(Token = "0x60014B1")]
	[Address(RVA = "0x1B93FA0", Offset = "0x1B8FFA0", Length = "0xB4")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
	}
}
