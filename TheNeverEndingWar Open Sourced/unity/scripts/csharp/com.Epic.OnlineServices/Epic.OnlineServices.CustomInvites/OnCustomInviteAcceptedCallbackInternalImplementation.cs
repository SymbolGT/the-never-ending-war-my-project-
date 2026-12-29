using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000640")]
internal static class OnCustomInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4001123")]
	private static OnCustomInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000653")]
	public static OnCustomInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6001A5C")]
		[Address(RVA = "0x1BA90BC", Offset = "0x1BA50BC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteAcceptedCallbackInternal))]
	[Token(Token = "0x6001A5D")]
	[Address(RVA = "0x1BAB7C8", Offset = "0x1BA77C8", Length = "0xB0")]
	public static void EntryPoint(ref OnCustomInviteAcceptedCallbackInfoInternal data)
	{
	}
}
