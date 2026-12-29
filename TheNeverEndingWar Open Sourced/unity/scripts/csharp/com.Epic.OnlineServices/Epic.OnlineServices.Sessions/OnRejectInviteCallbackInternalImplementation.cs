using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200014D")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000487")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700012B")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6000785")]
		[Address(RVA = "0x1B58674", Offset = "0x1B54674", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	[Token(Token = "0x6000786")]
	[Address(RVA = "0x1B585C8", Offset = "0x1B545C8", Length = "0xAC")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
	}
}
