using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055D")]
internal static class OnUserPreLogoutCallbackInternalImplementation
{
	[Token(Token = "0x4000E92")]
	private static OnUserPreLogoutCallbackInternal s_Delegate;

	[Token(Token = "0x1700054C")]
	public static OnUserPreLogoutCallbackInternal Delegate
	{
		[Token(Token = "0x60016DB")]
		[Address(RVA = "0x1B9BF60", Offset = "0x1B97F60", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUserPreLogoutCallbackInternal))]
	[Token(Token = "0x60016DC")]
	[Address(RVA = "0x1B9C90C", Offset = "0x1B9890C", Length = "0xB8")]
	public static IntegratedPlatformPreLogoutAction EntryPoint(ref UserPreLogoutCallbackInfoInternal data)
	{
		return IntegratedPlatformPreLogoutAction.ProcessLogoutImmediately;
	}
}
