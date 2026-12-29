using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004BF")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000D27")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x170004B1")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60014A6")]
		[Address(RVA = "0x1B8B7E0", Offset = "0x1B877E0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	[Token(Token = "0x60014A7")]
	[Address(RVA = "0x1B93BCC", Offset = "0x1B8FBCC", Length = "0xB4")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
	}
}
