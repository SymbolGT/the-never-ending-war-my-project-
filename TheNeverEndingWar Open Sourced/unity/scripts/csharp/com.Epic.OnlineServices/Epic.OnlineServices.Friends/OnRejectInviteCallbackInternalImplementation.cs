using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200058E")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000F04")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700057F")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001798")]
		[Address(RVA = "0x1B9E314", Offset = "0x1B9A314", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	[Token(Token = "0x6001799")]
	[Address(RVA = "0x1B9FEE0", Offset = "0x1B9BEE0", Length = "0xB0")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
	}
}
