using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055A")]
internal static class OnUserLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000E91")]
	private static OnUserLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700054B")]
	public static OnUserLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x60016D1")]
		[Address(RVA = "0x1B9B9B0", Offset = "0x1B979B0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUserLoginStatusChangedCallbackInternal))]
	[Token(Token = "0x60016D2")]
	[Address(RVA = "0x1B9C520", Offset = "0x1B98520", Length = "0xB4")]
	public static void EntryPoint(ref UserLoginStatusChangedCallbackInfoInternal data)
	{
	}
}
