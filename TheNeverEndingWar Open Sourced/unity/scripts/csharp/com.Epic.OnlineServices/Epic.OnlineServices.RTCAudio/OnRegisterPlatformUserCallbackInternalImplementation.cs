using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000253")]
internal static class OnRegisterPlatformUserCallbackInternalImplementation
{
	[Token(Token = "0x40006EF")]
	private static OnRegisterPlatformUserCallbackInternal s_Delegate;

	[Token(Token = "0x17000227")]
	public static OnRegisterPlatformUserCallbackInternal Delegate
	{
		[Token(Token = "0x6000B41")]
		[Address(RVA = "0x1B68D40", Offset = "0x1B64D40", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlatformUserCallbackInternal))]
	[Token(Token = "0x6000B42")]
	[Address(RVA = "0x1B68C8C", Offset = "0x1B64C8C", Length = "0xB4")]
	public static void EntryPoint(ref OnRegisterPlatformUserCallbackInfoInternal data)
	{
	}
}
