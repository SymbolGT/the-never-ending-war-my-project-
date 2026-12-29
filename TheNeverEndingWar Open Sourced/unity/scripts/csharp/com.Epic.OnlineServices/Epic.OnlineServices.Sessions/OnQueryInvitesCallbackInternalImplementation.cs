using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000147")]
internal static class OnQueryInvitesCallbackInternalImplementation
{
	[Token(Token = "0x4000485")]
	private static OnQueryInvitesCallbackInternal s_Delegate;

	[Token(Token = "0x17000129")]
	public static OnQueryInvitesCallbackInternal Delegate
	{
		[Token(Token = "0x6000771")]
		[Address(RVA = "0x1B57D70", Offset = "0x1B53D70", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
	[Token(Token = "0x6000772")]
	[Address(RVA = "0x1B57CBC", Offset = "0x1B53CBC", Length = "0xB4")]
	public static void EntryPoint(ref QueryInvitesCallbackInfoInternal data)
	{
	}
}
